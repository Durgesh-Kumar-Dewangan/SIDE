using ScreenStudio.Core.Enums;
using ScreenStudio.Core.Interfaces;
using ScreenStudio.Core.Models;

namespace ScreenStudio.Core.Services;

/// <summary>
/// Manages named styling/layout presets with explicit manual-update semantics
/// matching Screen Studio's observed Presets popover behavior.
/// </summary>
public sealed class PresetService : IPresetService
{
    private readonly List<PresetDefinition> _presets =
    [
        new()
        {
            Name = "1. YouTube",
            AspectRatio = AspectRatioPreset.Wide16x9,
            DefaultLayout = CameraLayoutMode.CameraOverlay,
            CameraAnchor = CameraAnchorPosition.BottomRight,
            Padding = 64,
            ShadowStrength = 0.55,
            BackgroundSource = BackgroundSourceType.Wallpaper,
            WallpaperId = "studio-midnight"
        },
        new()
        {
            Name = "2. Vertical (round camera)",
            AspectRatio = AspectRatioPreset.Portrait4x5,
            DefaultLayout = CameraLayoutMode.CameraOverlay,
            CameraAnchor = CameraAnchorPosition.BottomCenter,
            IsCircularCamera = true,
            Padding = 40,
            ShadowStrength = 0.55,
            BackgroundSource = BackgroundSourceType.Gradient,
            GradientStartHex = "#C33764",
            GradientEndHex = "#1D2671"
        },
        new()
        {
            Name = "3. Social (no camera)",
            AspectRatio = AspectRatioPreset.Vertical9x16,
            DefaultLayout = CameraLayoutMode.ScreenOnly,
            HideCamera = true,
            Padding = 28,
            ShadowStrength = 0.45,
            BackgroundSource = BackgroundSourceType.Color,
            SolidColorHex = "#4776E6"
        },
        new()
        {
            Name = "Raw recording",
            AspectRatio = AspectRatioPreset.Auto,
            DefaultLayout = CameraLayoutMode.ScreenOnly,
            HideCamera = true,
            Padding = 0,
            ShadowStrength = 0,
            BackgroundSource = BackgroundSourceType.Color,
            SolidColorHex = "#000000"
        }
    ];

    public IReadOnlyList<PresetDefinition> Presets => _presets;

    public bool MatchesProject(PresetDefinition preset, StudioProject project)
    {
        ArgumentNullException.ThrowIfNull(preset);
        ArgumentNullException.ThrowIfNull(project);

        return preset.AspectRatio == project.AspectRatio
            && preset.DefaultLayout == project.Camera.DefaultLayout
            && preset.CameraAnchor == project.Camera.AnchorPosition
            && preset.HideCamera == project.Camera.HideCamera
            && preset.IsCircularCamera == project.Camera.IsCircularOverlay
            && Math.Abs(preset.Padding - project.Background.Padding) < 0.5
            && Math.Abs(preset.ShadowStrength - project.Shadow.Strength) < 0.01
            && preset.BackgroundSource == project.Background.SourceType;
    }

    public void ApplyPreset(PresetDefinition preset, StudioProject project)
    {
        ArgumentNullException.ThrowIfNull(preset);
        ArgumentNullException.ThrowIfNull(project);

        project.AspectRatio = preset.AspectRatio;
        project.Camera.DefaultLayout = preset.DefaultLayout;
        project.Camera.AnchorPosition = preset.CameraAnchor;
        project.Camera.HideCamera = preset.HideCamera;
        project.Camera.IsCircularOverlay = preset.IsCircularCamera;
        project.Background.Padding = preset.Padding;
        project.Shadow.Strength = preset.ShadowStrength;
        project.Background.SourceType = preset.BackgroundSource;
        project.Background.WallpaperId = preset.WallpaperId;
        project.Background.GradientStartHex = preset.GradientStartHex;
        project.Background.GradientEndHex = preset.GradientEndHex;
        project.Background.SolidColorHex = preset.SolidColorHex;
        project.ModifiedAt = DateTimeOffset.UtcNow;
    }

    public PresetDefinition CreateFromProject(string name, StudioProject project)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(project);

        var preset = new PresetDefinition
        {
            Name = name.Trim(),
            AspectRatio = project.AspectRatio,
            DefaultLayout = project.Camera.DefaultLayout,
            CameraAnchor = project.Camera.AnchorPosition,
            HideCamera = project.Camera.HideCamera,
            IsCircularCamera = project.Camera.IsCircularOverlay,
            Padding = project.Background.Padding,
            ShadowStrength = project.Shadow.Strength,
            BackgroundSource = project.Background.SourceType,
            WallpaperId = project.Background.WallpaperId,
            GradientStartHex = project.Background.GradientStartHex,
            GradientEndHex = project.Background.GradientEndHex,
            SolidColorHex = project.Background.SolidColorHex
        };

        _presets.Add(preset);
        return preset;
    }

    public void UpdateFromProject(Guid presetId, StudioProject project)
    {
        ArgumentNullException.ThrowIfNull(project);
        var preset = _presets.FirstOrDefault(p => p.Id == presetId)
            ?? throw new KeyNotFoundException($"Preset {presetId} not found.");

        preset.AspectRatio = project.AspectRatio;
        preset.DefaultLayout = project.Camera.DefaultLayout;
        preset.CameraAnchor = project.Camera.AnchorPosition;
        preset.HideCamera = project.Camera.HideCamera;
        preset.IsCircularCamera = project.Camera.IsCircularOverlay;
        preset.Padding = project.Background.Padding;
        preset.ShadowStrength = project.Shadow.Strength;
        preset.BackgroundSource = project.Background.SourceType;
        preset.WallpaperId = project.Background.WallpaperId;
        preset.GradientStartHex = project.Background.GradientStartHex;
        preset.GradientEndHex = project.Background.GradientEndHex;
        preset.SolidColorHex = project.Background.SolidColorHex;
    }

    public void RenamePreset(Guid presetId, string newName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newName);
        var preset = _presets.FirstOrDefault(p => p.Id == presetId)
            ?? throw new KeyNotFoundException($"Preset {presetId} not found.");
        preset.Name = newName.Trim();
    }

    public void DeletePreset(Guid presetId)
    {
        _presets.RemoveAll(p => p.Id == presetId);
    }
}
