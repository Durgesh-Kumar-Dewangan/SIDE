using ScreenStudio.Core.Interfaces;

namespace ScreenStudio.Camera.Services;

/// <summary>
/// Milestone 3 & 6 host service for MediaCapture webcam enumeration/recording
/// and DirectML/ONNX background cutout segmentation.
/// </summary>
public sealed class MediaCaptureCameraService : ICameraCaptureService
{
    public bool SupportsCutoutSegmentation => false;

    public IReadOnlyList<CaptureDeviceInfo> EnumerateCameras() => [];

    public IReadOnlyList<string> GetSupportedResolutions(string cameraId) =>
        ["720p (30 fps)", "1080p (30 fps)", "1080p (60 fps)", "4K (30 fps)"];

    public Task StartPreviewAsync(string cameraId, string maxResolution, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException(
            "MediaCapture webcam preview is scheduled for Milestone 3.");

    public Task StopPreviewAsync(CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}
