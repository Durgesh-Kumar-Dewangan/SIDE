using ScreenStudio.Core.Enums;
using ScreenStudio.Core.Interfaces;
using ScreenStudio.Core.Models;
using ScreenStudio.Editor.Services;

namespace ScreenStudio.Export.Services;

/// <summary>
/// Export pipeline: SRT generation is fully implemented in Milestone 1;
/// FFmpeg MP4/GIF rendering & project packaging are scheduled for Milestone 7.
/// </summary>
public sealed class FfmpegExportService : IExportService
{
    private readonly TranscriptEditorService _transcriptEditor;

    public FfmpegExportService(TranscriptEditorService transcriptEditor)
    {
        _transcriptEditor = transcriptEditor;
    }

    public string GenerateSrtSubtitles(StudioProject project) =>
        _transcriptEditor.ExportSrt(project);

    public bool IsFfmpegAvailable(string ffmpegPath)
    {
        if (string.IsNullOrWhiteSpace(ffmpegPath))
        {
            return false;
        }

        if (File.Exists(ffmpegPath))
        {
            return true;
        }

        var pathEnv = Environment.GetEnvironmentVariable("PATH");
        if (string.IsNullOrEmpty(pathEnv))
        {
            return false;
        }

        var fileName = ffmpegPath.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)
            ? ffmpegPath
            : $"{ffmpegPath}.exe";

        return pathEnv
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Any(dir => File.Exists(Path.Combine(dir, fileName)) || File.Exists(Path.Combine(dir, ffmpegPath)));
    }

    public async Task<string> ExportAsync(
        StudioProject project,
        ExportOptions options,
        IProgress<ExportProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(options);

        if (options.Format == ExportFormat.SrtSubtitles)
        {
            var srt = GenerateSrtSubtitles(project);
            var targetPath = string.IsNullOrWhiteSpace(options.OutputPath)
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), $"{project.Name}.srt")
                : options.OutputPath;

            var dir = Path.GetDirectoryName(targetPath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            await File.WriteAllTextAsync(targetPath, srt, cancellationToken);
            progress?.Report(new ExportProgress(1.0, TimeSpan.Zero, "Exported SRT subtitles."));
            return targetPath;
        }

        throw new NotSupportedException(
            $"FFmpeg {options.Format} video/GIF/package rendering is scheduled for Milestone 7.");
    }
}
