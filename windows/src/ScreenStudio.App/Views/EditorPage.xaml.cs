using System.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Navigation;
using ScreenStudio.App.ViewModels;
using ScreenStudio.Core.Enums;
using ScreenStudio.Core.Models;

namespace ScreenStudio.App.Views;

public sealed partial class EditorPage : Page
{
    public EditorViewModel ViewModel { get; }

    public EditorPage()
    {
        ViewModel = App.AppHost.Services.GetRequiredService<EditorViewModel>();
        InitializeComponent();
        ViewModel.PropertyChanged += OnViewModelPropertyChanged;
        UpdateActiveInspectorPanel();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (e.Parameter is StudioProject project)
        {
            ViewModel.LoadProject(project);
        }
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(EditorViewModel.ActiveTab):
                UpdateActiveInspectorPanel();
                break;
            case nameof(EditorViewModel.ToastMessage):
                ToastBanner.Visibility = string.IsNullOrWhiteSpace(ViewModel.ToastMessage)
                    ? Visibility.Collapsed
                    : Visibility.Visible;
                break;
            case nameof(EditorViewModel.IsExportDialogOpen):
                ExportOverlay.Visibility = ViewModel.IsExportDialogOpen
                    ? Visibility.Visible
                    : Visibility.Collapsed;
                break;
            case nameof(EditorViewModel.IsCommandMenuOpen):
                CommandMenuOverlay.Visibility = ViewModel.IsCommandMenuOpen
                    ? Visibility.Visible
                    : Visibility.Collapsed;
                break;
        }
    }

    private void UpdateActiveInspectorPanel()
    {
        var tab = ViewModel.ActiveTab;
        StylePanel.Visibility = tab == RightInspectorTab.Style ? Visibility.Visible : Visibility.Collapsed;
        CursorPanel.Visibility = tab == RightInspectorTab.Cursor ? Visibility.Visible : Visibility.Collapsed;
        CameraPanel.Visibility = tab == RightInspectorTab.Camera ? Visibility.Visible : Visibility.Collapsed;
        FacePanel.Visibility = tab == RightInspectorTab.FaceEnhance ? Visibility.Visible : Visibility.Collapsed;
        CaptionsPanel.Visibility = tab == RightInspectorTab.Captions ? Visibility.Visible : Visibility.Collapsed;
        TranscriptPanel.Visibility = tab == RightInspectorTab.Transcript ? Visibility.Visible : Visibility.Collapsed;
        AudioPanel.Visibility = tab == RightInspectorTab.Audio ? Visibility.Visible : Visibility.Collapsed;
        ShortcutsPanel.Visibility = tab == RightInspectorTab.Shortcuts ? Visibility.Visible : Visibility.Collapsed;
        MotionPanel.Visibility = tab == RightInspectorTab.Motion ? Visibility.Visible : Visibility.Collapsed;
        ZoomEditorPanel.Visibility = tab == RightInspectorTab.ZoomEditor ? Visibility.Visible : Visibility.Collapsed;
        MaskEditorPanel.Visibility = tab == RightInspectorTab.MaskEditor ? Visibility.Visible : Visibility.Collapsed;
    }

    private void OnCommandMenuAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        ViewModel.ToggleCommandMenu();
        args.Handled = true;
    }

    private void OnUndoAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        ViewModel.Undo();
        args.Handled = true;
    }

    // Right rail tab switching
    private void OnSelectStyleTab(object sender, RoutedEventArgs e) => ViewModel.SelectRightTab(RightInspectorTab.Style);
    private void OnSelectCursorTab(object sender, RoutedEventArgs e) => ViewModel.SelectRightTab(RightInspectorTab.Cursor);
    private void OnSelectCameraTab(object sender, RoutedEventArgs e) => ViewModel.SelectRightTab(RightInspectorTab.Camera);
    private void OnSelectFaceTab(object sender, RoutedEventArgs e) => ViewModel.SelectRightTab(RightInspectorTab.FaceEnhance);
    private void OnSelectCaptionsTab(object sender, RoutedEventArgs e) => ViewModel.SelectRightTab(RightInspectorTab.Captions);
    private void OnSelectTranscriptTab(object sender, RoutedEventArgs e) => ViewModel.SelectRightTab(RightInspectorTab.Transcript);
    private void OnSelectAudioTab(object sender, RoutedEventArgs e) => ViewModel.SelectRightTab(RightInspectorTab.Audio);
    private void OnSelectShortcutsTab(object sender, RoutedEventArgs e) => ViewModel.SelectRightTab(RightInspectorTab.Shortcuts);
    private void OnSelectMotionTab(object sender, RoutedEventArgs e) => ViewModel.SelectRightTab(RightInspectorTab.Motion);

    // Timeline sub-editor triggers
    private void OnOpenZoomEditorClicked(object sender, RoutedEventArgs e) => ViewModel.OpenZoomEditor(null);
    private void OnOpenMaskEditorClicked(object sender, RoutedEventArgs e) => ViewModel.OpenMaskEditor(null);

    // Presets
    private void OnApplyPresetClicked(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: PresetDefinition preset })
        {
            ViewModel.ApplyPreset(preset);
        }
    }

    // Aspect ratios & Reel mode
    private void OnAspectAutoClicked(object sender, RoutedEventArgs e) { ViewModel.Project.AspectRatio = AspectRatioPreset.Auto; ViewModel.RefreshDerivedState(); }
    private void OnAspectWideClicked(object sender, RoutedEventArgs e) { ViewModel.Project.AspectRatio = AspectRatioPreset.Wide16x9; ViewModel.RefreshDerivedState(); }
    private void OnAspectSquareClicked(object sender, RoutedEventArgs e) { ViewModel.Project.AspectRatio = AspectRatioPreset.Square1x1; ViewModel.RefreshDerivedState(); }
    private void OnAspectPortraitClicked(object sender, RoutedEventArgs e) { ViewModel.Project.AspectRatio = AspectRatioPreset.Portrait4x5; ViewModel.RefreshDerivedState(); }
    private void OnAspectVerticalClicked(object sender, RoutedEventArgs e) { ViewModel.Project.AspectRatio = AspectRatioPreset.Vertical9x16; ViewModel.RefreshDerivedState(); }

    private void OnReelOffClicked(object sender, RoutedEventArgs e) => ViewModel.Project.ReelMode = ReelModeOverlay.Off;
    private void OnReelInstagramClicked(object sender, RoutedEventArgs e) => ViewModel.Project.ReelMode = ReelModeOverlay.Instagram;
    private void OnReelTikTokClicked(object sender, RoutedEventArgs e) => ViewModel.Project.ReelMode = ReelModeOverlay.TikTok;
    private void OnReelYouTubeClicked(object sender, RoutedEventArgs e) => ViewModel.Project.ReelMode = ReelModeOverlay.YouTube;

    // Shadow & Audio styles
    private void OnShadowClassicClicked(object sender, RoutedEventArgs e) => ViewModel.Project.Shadow.Style = ShadowStyle.Classic;
    private void OnShadowDirectionalClicked(object sender, RoutedEventArgs e) => ViewModel.Project.Shadow.Style = ShadowStyle.Directional;
    private void OnAudioStandardClicked(object sender, RoutedEventArgs e) => ViewModel.Project.Audio.EnhancementMode = AudioEnhancementMode.Standard;
    private void OnAudioNoiseClicked(object sender, RoutedEventArgs e) => ViewModel.Project.Audio.EnhancementMode = AudioEnhancementMode.NoiseReduction;
    private void OnAudioPodcastClicked(object sender, RoutedEventArgs e) => ViewModel.Project.Audio.EnhancementMode = AudioEnhancementMode.Podcast;

    // Camera layouts & 8-dot anchor grid
    private void OnLayoutOverlayClicked(object sender, RoutedEventArgs e) => ViewModel.Project.Camera.DefaultLayout = CameraLayoutMode.CameraOverlay;
    private void OnLayoutSplitClicked(object sender, RoutedEventArgs e) => ViewModel.Project.Camera.DefaultLayout = CameraLayoutMode.SplitScreen;
    private void OnLayoutCutoutClicked(object sender, RoutedEventArgs e) => ViewModel.Project.Camera.DefaultLayout = CameraLayoutMode.CameraCutout;
    private void OnAnchorTopLeft(object sender, RoutedEventArgs e) => ViewModel.Project.Camera.AnchorPosition = CameraAnchorPosition.TopLeft;
    private void OnAnchorTopCenter(object sender, RoutedEventArgs e) => ViewModel.Project.Camera.AnchorPosition = CameraAnchorPosition.TopCenter;
    private void OnAnchorTopRight(object sender, RoutedEventArgs e) => ViewModel.Project.Camera.AnchorPosition = CameraAnchorPosition.TopRight;
    private void OnAnchorMidLeft(object sender, RoutedEventArgs e) => ViewModel.Project.Camera.AnchorPosition = CameraAnchorPosition.MiddleLeft;
    private void OnAnchorMidRight(object sender, RoutedEventArgs e) => ViewModel.Project.Camera.AnchorPosition = CameraAnchorPosition.MiddleRight;
    private void OnAnchorBottomLeft(object sender, RoutedEventArgs e) => ViewModel.Project.Camera.AnchorPosition = CameraAnchorPosition.BottomLeft;
    private void OnAnchorBottomCenter(object sender, RoutedEventArgs e) => ViewModel.Project.Camera.AnchorPosition = CameraAnchorPosition.BottomCenter;
    private void OnAnchorBottomRight(object sender, RoutedEventArgs e) => ViewModel.Project.Camera.AnchorPosition = CameraAnchorPosition.BottomRight;

    // Zoom & Mask sub-editors
    private void OnZoomClassicClicked(object sender, RoutedEventArgs e)
    {
        if (ViewModel.SelectedZoom is not null) ViewModel.SelectedZoom.Style = ZoomStyle.Classic;
    }

    private void OnZoomLoupeClicked(object sender, RoutedEventArgs e)
    {
        if (ViewModel.SelectedZoom is not null) ViewModel.SelectedZoom.Style = ZoomStyle.Loupe;
    }

    private void OnToggleInstantZoomToggled(object sender, RoutedEventArgs e)
    {
        if (ViewModel.SelectedZoom is not null && sender is ToggleSwitch sw)
        {
            ViewModel.SelectedZoom.InstantAnimation = sw.IsOn;
        }
    }

    private void OnZoomLevelChanged(object sender, RangeBaseValueChangedEventArgs e)
    {
        if (ViewModel.SelectedZoom is not null)
        {
            ViewModel.SelectedZoom.Level = e.NewValue;
        }
    }

    private void OnMaskSensitiveClicked(object sender, RoutedEventArgs e)
    {
        if (ViewModel.SelectedMask is not null) ViewModel.SelectedMask.Type = MaskType.SensitiveData;
    }

    private void OnMaskHighlightClicked(object sender, RoutedEventArgs e)
    {
        if (ViewModel.SelectedMask is not null) ViewModel.SelectedMask.Type = MaskType.Highlight;
    }

    private void OnMaskOpacityChanged(object sender, RangeBaseValueChangedEventArgs e)
    {
        if (ViewModel.SelectedMask is not null)
        {
            ViewModel.SelectedMask.HighlightOpacity = e.NewValue;
        }
    }
}
