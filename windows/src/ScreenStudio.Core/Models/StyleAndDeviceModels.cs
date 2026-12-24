using ScreenStudio.Core.Enums;

namespace ScreenStudio.Core.Models;

public sealed class BackgroundSettings
{
    public BackgroundSourceType SourceType { get; set; } = BackgroundSourceType.Wallpaper;
    public WallpaperCategory WallpaperCategory { get; set; } = WallpaperCategory.Studio;
    public string WallpaperId { get; set; } = "studio-midnight";
    public string GradientStartHex { get; set; } = "#C33764";
    public string GradientEndHex { get; set; } = "#1D2671";
    public double GradientHueShift { get; set; }
    public string SolidColorHex { get; set; } = "#4776E6";
    public string? CustomImagePath { get; set; }
    public double BackgroundBlur { get; set; }
    public string UnsplashQuery { get; set; } = string.Empty;
    public double Padding { get; set; } = 64.0;
}

public sealed class InsetSettings
{
    public bool IsEnabled { get; set; }
    public double Size { get; set; } = 12.0;
    public string ColorHex { get; set; } = "#000000";
    public double Opacity { get; set; } = 0.6;
    public double OffsetX { get; set; }
    public double OffsetY { get; set; }
}

public sealed class ShadowSettings
{
    public double Strength { get; set; } = 0.55;
    public ShadowStyle Style { get; set; } = ShadowStyle.Classic;
    public double AngleDegrees { get; set; } = 90.0;
    public double Distance { get; set; } = 24.0;
    public double Softness { get; set; } = 48.0;
}

public sealed class CursorSettings
{
    public double Size { get; set; } = 1.0;
    public CursorStyle Style { get; set; } = CursorStyle.ClassicPointer;
    public IllustratedCursorVariant Variant { get; set; } = IllustratedCursorVariant.YellowArrow;
    public bool AlwaysUsePointerCursor { get; set; }
    public bool HideCursorIfNotMoving { get; set; }
    public bool LoopCursorPosition { get; set; }
    public double LoopCursorPositionDurationSeconds { get; set; } = 1.0;
    public bool HideCursor { get; set; }
    public bool SmoothMovement { get; set; } = true;
    public double SmoothingFactor { get; set; } = 0.25;
    public bool ClickEffectEnabled { get; set; } = true;
    public bool ClickSoundEnabled { get; set; }
    public bool MotionBlurEnabled { get; set; } = true;
}

public sealed class CameraSettings
{
    public bool HideCamera { get; set; }
    public CameraLayoutMode DefaultLayout { get; set; } = CameraLayoutMode.CameraOverlay;
    public CameraAnchorPosition AnchorPosition { get; set; } = CameraAnchorPosition.BottomRight;
    public double CornerRadius { get; set; } = 20.0;
    public bool IsCircularOverlay { get; set; }
    public bool HideDuringSilence { get; set; }
    public bool FaceTrackingEnabled { get; set; }
    public string LookPreset { get; set; } = "Natural";
    public double LookStrength { get; set; } = 0.5;
    public double SharpenStrength { get; set; }
    public bool SmartAvoidCursor { get; set; } = true;
}

public sealed class AudioSettings
{
    public AudioEnhancementMode EnhancementMode { get; set; } = AudioEnhancementMode.Standard;
    public double MasterVolume { get; set; } = 1.0;
    public bool IsMuted { get; set; }
    public string? BackgroundMusicPath { get; set; }
    public double BackgroundMusicVolume { get; set; } = 0.2;
}

public sealed class CaptionStyleSettings
{
    public bool IsEnabled { get; set; }
    public string FontFamily { get; set; } = "Segoe UI Variable Display";
    public double FontSize { get; set; } = 28.0;
    public string PresetName { get; set; } = "Studio Pill";
    public string TextColorHex { get; set; } = "#FFFFFF";
    public string BackgroundColorHex { get; set; } = "#CC0C0C12";
}

public sealed class KeyboardOverlaySettings
{
    public bool IsEnabled { get; set; }
    public double Scale { get; set; } = 1.0;
    public CameraAnchorPosition Position { get; set; } = CameraAnchorPosition.BottomCenter;
}

public sealed class SpeakerNotesSettings
{
    public string NotesText { get; set; } = string.Empty;
    public bool IsAutoScrolling { get; set; }
    public double PrompterSpeed { get; set; } = 1.0;
    public double NotepadOpacity { get; set; } = 0.9;
    public double FontSize { get; set; } = 16.0;
}

public sealed class RecordingConfiguration
{
    public CaptureMode Mode { get; set; } = CaptureMode.Window;
    public string? SelectedDisplayId { get; set; }
    public nint SelectedWindowHandle { get; set; }
    public Rect2D? SelectedArea { get; set; }
    public int TargetFps { get; set; } = 60;
    public int CountdownSeconds { get; set; } = 3;
    public bool HideDesktopIcons { get; set; } = true;
    public string? SelectedCameraId { get; set; }
    public string MaxCameraResolution { get; set; } = "1080p";
    public bool HideCameraPreview { get; set; }
    public string? SelectedMicrophoneId { get; set; }
    public bool ReduceNoiseAndNormalize { get; set; }
    public bool DisableAutoGainControl { get; set; }
    public SystemAudioMode SystemAudioMode { get; set; } = SystemAudioMode.Disabled;
    public List<int> SelectedProcessIds { get; set; } = [];
}
