using System.Text.Json;
using ScreenStudio.Core.Interfaces;
using ScreenStudio.Core.Models;

namespace ScreenStudio.Editor.Services;

public sealed class ProjectStore : IProjectStore
{
    private const string ProjectFileName = "project.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task SaveProjectAsync(StudioProject project, string projectDirectory, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentException.ThrowIfNullOrWhiteSpace(projectDirectory);

        Directory.CreateDirectory(projectDirectory);
        Directory.CreateDirectory(Path.Combine(projectDirectory, "media"));
        Directory.CreateDirectory(Path.Combine(projectDirectory, "telemetry"));
        Directory.CreateDirectory(Path.Combine(projectDirectory, "recovery"));
        Directory.CreateDirectory(Path.Combine(projectDirectory, "assets"));

        project.ProjectDirectory = projectDirectory;
        project.ModifiedAt = DateTimeOffset.UtcNow;

        var jsonPath = Path.Combine(projectDirectory, ProjectFileName);
        await using var stream = File.Create(jsonPath);
        await JsonSerializer.SerializeAsync(stream, project, JsonOptions, cancellationToken);
    }

    public async Task<StudioProject> LoadProjectAsync(string projectDirectory, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(projectDirectory);
        var jsonPath = Path.Combine(projectDirectory, ProjectFileName);
        if (!File.Exists(jsonPath))
        {
            throw new FileNotFoundException($"Project manifest not found in '{projectDirectory}'.", jsonPath);
        }

        await using var stream = File.OpenRead(jsonPath);
        var project = await JsonSerializer.DeserializeAsync<StudioProject>(stream, JsonOptions, cancellationToken)
            ?? throw new InvalidDataException($"Unable to deserialize project manifest '{jsonPath}'.");

        project.ProjectDirectory = projectDirectory;
        return project;
    }

    public async Task<IReadOnlyList<RecentProjectSummary>> ListRecentProjectsAsync(string rootDirectory, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(rootDirectory) || !Directory.Exists(rootDirectory))
        {
            return [];
        }

        var results = new List<RecentProjectSummary>();
        foreach (var dir in Directory.EnumerateDirectories(rootDirectory, "*.wstudio"))
        {
            var manifest = Path.Combine(dir, ProjectFileName);
            if (!File.Exists(manifest))
            {
                continue;
            }

            try
            {
                var project = await LoadProjectAsync(dir, cancellationToken);
                results.Add(new RecentProjectSummary(
                    project.Name,
                    dir,
                    project.ModifiedAt,
                    project.TotalDuration,
                    project.HasCameraTrack));
            }
            catch (Exception ex) when (ex is IOException or JsonException or InvalidDataException)
            {
                // Skip unreadable bundles without crashing the browser.
            }
        }

        return results.OrderByDescending(r => r.ModifiedAt).ToList();
    }

    public Task MoveToTrashAsync(string projectDirectory, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(projectDirectory);
        if (!Directory.Exists(projectDirectory))
        {
            return Task.CompletedTask;
        }

        var parent = Path.GetDirectoryName(projectDirectory) ?? Environment.CurrentDirectory;
        var trashDir = Path.Combine(parent, ".Trash");
        Directory.CreateDirectory(trashDir);
        var destination = Path.Combine(trashDir, $"{Path.GetFileName(projectDirectory)}_{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}");
        Directory.Move(projectDirectory, destination);
        return Task.CompletedTask;
    }
}
