using System.Text.Json;
using ScreenStudio.Core.Interfaces;
using ScreenStudio.Core.Models;

namespace ScreenStudio.Core.Services;

/// <summary>
/// Strictly registers verified shortcuts from KEYBOARD_SHORTCUTS.md mapped to Windows keys,
/// plus the configurable Global Record shortcut slot.
/// </summary>
public sealed class ShortcutRegistry : IShortcutRegistry
{
    private readonly List<ShortcutBinding> _bindings =
    [
        new("command_menu", "Open Command menu", "Ctrl+K", "Video Editor", true),
        new("undo", "Undo last editing action", "Ctrl+Z", "Video Editor", true),
        new("cut_video", "Cut selected words out of video", "Delete", "Transcript Editor", true),
        new("cut_transcript_only", "Cut selected words from transcript only", "Ctrl+Delete", "Transcript Editor", true),
        new("paste_bg_image", "Paste background image while hovering", "Ctrl+V", "Style → Background → Image", true),
        new("global_record", "Start / stop recording globally (configurable)", "Ctrl+Shift+R", "Global", false)
    ];

    public IReadOnlyList<ShortcutBinding> GetAllBindings() => _bindings;

    public ShortcutBinding? FindById(string id) =>
        _bindings.FirstOrDefault(b => string.Equals(b.Id, id, StringComparison.OrdinalIgnoreCase));
}

public sealed class SettingsService : ISettingsService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly string _settingsFilePath;

    public AppSettings Current { get; private set; } = new();

    public SettingsService(string? settingsFilePath = null)
    {
        _settingsFilePath = settingsFilePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ScreenStudioWindows",
            "settings.json");
    }

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_settingsFilePath))
        {
            Current = new AppSettings();
            return;
        }

        await using var stream = File.OpenRead(_settingsFilePath);
        var loaded = await JsonSerializer.DeserializeAsync<AppSettings>(stream, JsonOptions, cancellationToken);
        Current = loaded ?? new AppSettings();
    }

    public async Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);
        var directory = Path.GetDirectoryName(_settingsFilePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using var stream = File.Create(_settingsFilePath);
        await JsonSerializer.SerializeAsync(stream, settings, JsonOptions, cancellationToken);
        Current = settings;
    }
}
