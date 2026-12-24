namespace ScreenStudio.Core.Enums;

public enum CaptureMode
{
    Display,
    Window,
    Area,
    Device
}

public enum SystemAudioMode
{
    Disabled,
    AllApps,
    SelectedApps
}

public enum AudioEnhancementMode
{
    Standard,
    NoiseReduction,
    Podcast
}

public enum AspectRatioPreset
{
    Auto,
    Wide16x9,
    Square1x1,
    Portrait4x5,
    Vertical9x16
}

public enum ReelModeOverlay
{
    Off,
    Instagram,
    TikTok,
    YouTube
}

public enum PreviewQuality
{
    Quarter,
    Half,
    Full
}

public enum BackgroundSourceType
{
    Wallpaper,
    Gradient,
    Color,
    Image,
    Unsplash
}

public enum WallpaperCategory
{
    Favorites,
    Studio,
    Spring,
    Sunset,
    Radiant
}

public enum ShadowStyle
{
    Classic,
    Directional
}

public enum CursorStyle
{
    ClassicPointer,
    RoundedPointer,
    DotCircle,
    IllustratedPack,
    SolidLight,
    DarkOutlined
}

public enum IllustratedCursorVariant
{
    YellowArrow,
    BlueArrow,
    RedArrow,
    RedDot,
    Hand,
    Pencil,
    Rocket
}

public enum CameraLayoutMode
{
    FullscreenCamera,
    SplitScreen,
    CameraOverlay,
    ScreenOnly,
    CameraCutout
}

/// <summary>
/// 8-dot perimeter camera anchor grid (no center dot, matching reference UI).
/// </summary>
public enum CameraAnchorPosition
{
    TopLeft,
    TopCenter,
    TopRight,
    MiddleLeft,
    MiddleRight,
    BottomLeft,
    BottomCenter,
    BottomRight
}

public enum ZoomStyle
{
    Classic,
    Loupe
}

public enum ZoomPositionMode
{
    Auto,
    Manual
}

public enum MaskType
{
    SensitiveData,
    Highlight
}

public enum RightInspectorTab
{
    Style,
    Cursor,
    Camera,
    FaceEnhance,
    Captions,
    Transcript,
    Audio,
    Shortcuts,
    Motion,
    ZoomEditor,
    MaskEditor
}

public enum ExportFormat
{
    Mp4,
    Gif,
    SrtSubtitles,
    ProjectPackage
}

public enum ExportResolution
{
    P720,
    P1080,
    Uhd4K
}

public enum ExportQualityPreset
{
    High,
    Balanced,
    Compact
}

public enum VideoEncoderPreference
{
    AutoHardware,
    Nvenc,
    QuickSync,
    Amf,
    SoftwareX264
}

public enum AppPage
{
    Dashboard,
    Editor,
    Settings
}
