using ScreenStudio.Core.Interfaces;

namespace ScreenStudio.Audio.Services;

/// <summary>
/// Milestone 3 host service for WASAPI microphone capture, metering, and loopback/process-loopback audio.
/// </summary>
public sealed class WasapiAudioCaptureService : IAudioCaptureService
{
    public event EventHandler<double>? MicrophoneLevelChanged;

    /// <summary>
    /// Per-app WASAPI Process Loopback requires Windows 10 Build 20348+ or Windows 11.
    /// </summary>
    public bool SupportsPerAppLoopback =>
        OperatingSystem.IsWindowsVersionAtLeast(10, 0, 20348);

    public IReadOnlyList<CaptureDeviceInfo> EnumerateMicrophones() => [];

    public IReadOnlyList<RunningAppInfo> EnumerateAudioApplications() => [];

    public Task StartMonitoringAsync(string? microphoneId, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException(
            "WASAPI microphone capture and live level metering are scheduled for Milestone 3.");

    public Task StopMonitoringAsync(CancellationToken cancellationToken = default)
    {
        MicrophoneLevelChanged?.Invoke(this, 0.0);
        return Task.CompletedTask;
    }
}
