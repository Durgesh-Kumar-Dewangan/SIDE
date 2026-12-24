using ScreenStudio.Core.Interfaces;
using ScreenStudio.Core.Models;

namespace ScreenStudio.Rendering.Services;

/// <summary>
/// Milestone 4-6 host service for Direct3D 11 / Direct2D GPU frame composition
/// (wallpaper/gradient/blur, inset, shadow, Classic/Loupe zoom, motion blur, cursor, masks, camera layouts).
/// </summary>
public sealed class Direct3DRenderPipeline : IRenderPipeline
{
    public bool IsGpuInitialized { get; private set; }

    public Task InitializeAsync(CancellationToken cancellationToken = default) =>
        throw new NotSupportedException(
            "Direct3D 11 / Direct2D GPU compositor initialization is scheduled for Milestone 4.");

    public Task RenderPreviewFrameAsync(StudioProject project, TimeSpan position, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException(
            "GPU preview frame composition is scheduled for Milestone 4.");
}
