using ScreenStudio.Core.Enums;

namespace ScreenStudio.Core.Models;

/// <summary>
/// Root non-destructive project document persisted to project.json inside a .wstudio bundle.
/// </summary>
public sealed class StudioProject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "Untitled Recording";
    public string BundleExtension { get; set; } = ".wstudio";
    public string? ProjectDirectory { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset ModifiedAt { get; set; } = DateTimeOffset.UtcNow;

    public string DisplayFileName => $"{Name}{BundleExtension}";

    // Source media metadata (decoupled from cursor telemetry)
    public string? ScreenMediaRelativePath { get; set; }
    public string? CameraMediaRelativePath { get; set; }
    public string? MicAudioRelativePath { get; set; }
    public string? SystemAudioRelativePath { get; set; }
    public string? CursorTelemetryRelativePath { get; set; }
    public bool HasCameraTrack => !string.IsNullOrWhiteSpace(CameraMediaRelativePath);
    public bool IsDeviceRecording { get; set; }
    public int SourceWidth { get; set; } = 1920;
    public int SourceHeight { get; set; } = 1080;
    public int SourceFps { get; set; } = 60;

    // Canvas & Aspect
    public AspectRatioPreset AspectRatio { get; set; } = AspectRatioPreset.Auto;
    public ReelModeOverlay ReelMode { get; set; } = ReelModeOverlay.Off;
    public PreviewQuality PreviewQuality { get; set; } = PreviewQuality.Full;
    public Rect2D CropBounds { get; set; } = new(0, 0, 1, 1);

    // Styling & Effects
    public BackgroundSettings Background { get; set; } = new();
    public InsetSettings Inset { get; set; } = new();
    public ShadowSettings Shadow { get; set; } = new();
    public CursorSettings Cursor { get; set; } = new();
    public CameraSettings Camera { get; set; } = new();
    public AudioSettings Audio { get; set; } = new();
    public CaptionStyleSettings Captions { get; set; } = new();
    public KeyboardOverlaySettings KeyboardOverlay { get; set; } = new();

    // Timeline tracks
    public List<TimelineClip> Clips { get; set; } = [];
    public List<ZoomSegment> ZoomSegments { get; set; } = [];
    public List<MaskSegment> MaskSegments { get; set; } = [];
    public List<TranscriptWord> TranscriptWords { get; set; } = [];
    public List<TranscriptPause> TranscriptPauses { get; set; } = [];
    public List<CursorTelemetrySample> CursorSamples { get; set; } = [];
    public bool ShowDeletedTranscriptText { get; set; } = true;

    public TimeSpan TotalDuration =>
        Clips.Count == 0
            ? TimeSpan.Zero
            : TimeSpan.FromSeconds(Clips.Sum(c => c.OutputDuration.TotalSeconds));
}

public sealed class PresetDefinition
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public AspectRatioPreset AspectRatio { get; set; } = AspectRatioPreset.Auto;
    public CameraLayoutMode DefaultLayout { get; set; } = CameraLayoutMode.CameraOverlay;
    public CameraAnchorPosition CameraAnchor { get; set; } = CameraAnchorPosition.BottomRight;
    public bool HideCamera { get; set; }
    public bool IsCircularCamera { get; set; }
    public double Padding { get; set; } = 64.0;
    public double ShadowStrength { get; set; } = 0.55;
    public BackgroundSourceType BackgroundSource { get; set; } = BackgroundSourceType.Wallpaper;
    public string WallpaperId { get; set; } = "studio-midnight";
    public string GradientStartHex { get; set; } = "#C33764";
    public string GradientEndHex { get; set; } = "#1D2671";
    public string SolidColorHex { get; set; } = "#4776E6";
}

public sealed class ExportOptions
{
    public ExportFormat Format { get; set; } = ExportFormat.Mp4;
    public ExportResolution Resolution { get; set; } = ExportResolution.P1080;
    public int FrameRate { get; set; } = 60;
    public ExportQualityPreset Quality { get; set; } = ExportQualityPreset.High;
    public VideoEncoderPreference Encoder { get; set; } = VideoEncoderPreference.AutoHardware;
    public string OutputPath { get; set; } = string.Empty;
    public bool CopyToClipboardAfterExport { get; set; }
}

public sealed class AppSettings
{
    public string ProjectsDirectory { get; set; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), "ScreenStudio");
    public string GlobalRecordShortcut { get; set; } = "Ctrl+Shift+R";
    public string FfmpegExecutablePath { get; set; } = "ffmpeg";
    public bool AnalyticsOptOut { get; set; } = true;
    public bool CrashRecoveryEnabled { get; set; } = true;
    public int AutosaveIntervalSeconds { get; set; } = 2;
    public bool LocalTranscriptionEnabled { get; set; } = true;
    public string? UnsplashApiKey { get; set; }
    public int DefaultCountdownSeconds { get; set; } = 3;
    public bool DefaultHideDesktopIcons { get; set; } = true;
}

public sealed record ShortcutBinding(
    string Id,
    string ActionName,
    string KeyGesture,
    string Context,
    bool IsVerifiedFromReference);

public sealed record RecentProjectSummary(
    string Name,
    string ProjectDirectory,
    DateTimeOffset ModifiedAt,
    TimeSpan Duration,
    bool HasCamera);
