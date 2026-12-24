using ScreenStudio.Core.Interfaces;
using ScreenStudio.Core.Models;

namespace ScreenStudio.Capture.Services;

/// <summary>
/// Milestone 2 host service for Windows Graphics Capture, decoupled WH_MOUSE_LL cursor telemetry,
/// exact window resizing, desktop icon toggling, and 2-second crash-recovery chunk flushing.
/// Full capture loop is scheduled for Milestone 2 (not faked in Milestone 1).
/// </summary>
public sealed class WindowsCaptureCoordinator : ICaptureCoordinator
{
    public bool IsRecording { get; private set; }
    public bool IsPaused { get; private set; }

    public IReadOnlyList<CaptureDeviceInfo> EnumerateDisplays()
    {
        // Primary display fallback metadata until Win32 EnumDisplayMonitors is wired in Milestone 2.
        return
        [
            new CaptureDeviceInfo("display-primary", "Primary Monitor (pending M2 enumeration)", true, 1920, 1080)
        ];
    }

    public IReadOnlyList<RunningAppInfo> EnumerateWindows() => [];

    public Task StartRecordingAsync(
        RecordingConfiguration configuration,
        string outputDirectory,
        CancellationToken cancellationToken = default) =>
        throw new NotSupportedException(
            "Windows Graphics Capture engine is scheduled for Milestone 2. No fake recording is started.");

    public Task PauseRecordingAsync(CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("Pause/Resume capture is scheduled for Milestone 2.");

    public Task ResumeRecordingAsync(CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("Pause/Resume capture is scheduled for Milestone 2.");

    public Task<string> StopRecordingAsync(CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("Windows Graphics Capture engine is scheduled for Milestone 2.");

    public bool TryResizeTargetWindow(nint hwnd, int width, int height) => false;

    public bool TrySetDesktopIconsVisible(bool visible) => false;
}
