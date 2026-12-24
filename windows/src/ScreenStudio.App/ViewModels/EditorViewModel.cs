using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ScreenStudio.Core.Enums;
using ScreenStudio.Core.Interfaces;
using ScreenStudio.Core.Models;
using ScreenStudio.Editor.Services;

namespace ScreenStudio.App.ViewModels;

public sealed partial class EditorViewModel : ObservableObject
{
    private readonly IUndoRedoService _undoRedo;
    private readonly IPresetService _presetService;
    private readonly IProjectStore _projectStore;
    private readonly IExportService _exportService;
    private readonly ISettingsService _settingsService;
    private readonly IShortcutRegistry _shortcutRegistry;
    private readonly INavigationService _navigationService;
    private readonly TimelineEditorService _timelineEditor;
    private readonly TranscriptEditorService _transcriptEditor;

    [ObservableProperty]
    private StudioProject _project = new();

    [ObservableProperty]
    private RightInspectorTab _activeTab = RightInspectorTab.Style;

    [ObservableProperty]
    private BackgroundSourceType _selectedBackgroundTab = BackgroundSourceType.Wallpaper;

    [ObservableProperty]
    private WallpaperCategory _selectedWallpaperCategory = WallpaperCategory.Studio;

    [ObservableProperty]
    private ZoomSegment? _selectedZoom;

    [ObservableProperty]
    private MaskSegment? _selectedMask;

    [ObservableProperty]
    private TimeSpan _playheadPosition = TimeSpan.FromSeconds(1);

    [ObservableProperty]
    private double _canvasZoomPercent = 100.0;

    [ObservableProperty]
    private double _timelineZoomScale = 1.0;

    [ObservableProperty]
    private bool _isPlaying;

    [ObservableProperty]
    private bool _showWaveform = true;

    [ObservableProperty]
    private double _playbackSpeed = 1.0;

    [ObservableProperty]
    private string _newPresetName = string.Empty;

    [ObservableProperty]
    private string? _toastMessage;

    [ObservableProperty]
    private bool _isExportDialogOpen;

    [ObservableProperty]
    private string _exportStatusMessage = "FFmpeg MP4/GIF rendering is scheduled for Milestone 7. SRT subtitle export works now.";

    [ObservableProperty]
    private bool _isCommandMenuOpen;

    [ObservableProperty]
    private string _commandSearchQuery = string.Empty;

    public ObservableCollection<PresetDefinition> Presets { get; } = [];
    public ObservableCollection<CutJunction> CutJunctions { get; } = [];
    public ObservableCollection<ShortcutBinding> Shortcuts { get; } = [];

    public bool CanUndo => _undoRedo.CanUndo;
    public bool CanRedo => _undoRedo.CanRedo;
    public bool ShowReelModeButton => Project.AspectRatio is AspectRatioPreset.Portrait4x5 or AspectRatioPreset.Vertical9x16;
    public int FillerWordCount => _transcriptEditor.CountActiveFillerWords(Project);
    public int TightenablePauseCount => _transcriptEditor.CountActiveTightenablePauses(Project);
    public string FormattedPlayhead => FormatTimecode(PlayheadPosition);
    public string FormattedTotalDuration => FormatTimecode(Project.TotalDuration);
    public string ActiveRightPanelTitle => ActiveTab.ToString();

    public EditorViewModel(
        IUndoRedoService undoRedo,
        IPresetService presetService,
        IProjectStore projectStore,
        IExportService exportService,
        ISettingsService settingsService,
        IShortcutRegistry shortcutRegistry,
        INavigationService navigationService,
        TimelineEditorService timelineEditor,
        TranscriptEditorService transcriptEditor)
    {
        _undoRedo = undoRedo;
        _presetService = presetService;
        _projectStore = projectStore;
        _exportService = exportService;
        _settingsService = settingsService;
        _shortcutRegistry = shortcutRegistry;
        _navigationService = navigationService;
        _timelineEditor = timelineEditor;
        _transcriptEditor = transcriptEditor;

        _undoRedo.StateChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(CanUndo));
            OnPropertyChanged(nameof(CanRedo));
            ToastMessage = _undoRedo.LastToastMessage;
            RefreshDerivedState();
        };

        ReloadPresets();
        foreach (var binding in _shortcutRegistry.GetAllBindings())
        {
            Shortcuts.Add(binding);
        }
    }

    public void LoadProject(StudioProject project)
    {
        Project = project;
        SelectedZoom = project.ZoomSegments.FirstOrDefault();
        SelectedMask = project.MaskSegments.FirstOrDefault();
        PlayheadPosition = TimeSpan.FromSeconds(Math.Min(1.0, project.TotalDuration.TotalSeconds));
        _undoRedo.Clear();
        RefreshDerivedState();
    }

    public void RefreshDerivedState()
    {
        CutJunctions.Clear();
        foreach (var junction in _timelineEditor.ComputeCutJunctions(Project.Clips))
        {
            CutJunctions.Add(junction);
        }

        OnPropertyChanged(nameof(ShowReelModeButton));
        OnPropertyChanged(nameof(FillerWordCount));
        OnPropertyChanged(nameof(TightenablePauseCount));
        OnPropertyChanged(nameof(FormattedPlayhead));
        OnPropertyChanged(nameof(FormattedTotalDuration));
    }

    public bool DoesPresetMatch(PresetDefinition preset) => _presetService.MatchesProject(preset, Project);

    [RelayCommand]
    public void SelectRightTab(RightInspectorTab tab) => ActiveTab = tab;

    [RelayCommand]
    public void CloseSubEditor() => ActiveTab = RightInspectorTab.Style;

    [RelayCommand]
    public void OpenZoomEditor(ZoomSegment? zoom)
    {
        SelectedZoom = zoom ?? Project.ZoomSegments.FirstOrDefault();
        ActiveTab = RightInspectorTab.ZoomEditor;
    }

    [RelayCommand]
    public void OpenMaskEditor(MaskSegment? mask)
    {
        SelectedMask = mask ?? Project.MaskSegments.FirstOrDefault();
        ActiveTab = RightInspectorTab.MaskEditor;
    }

    [RelayCommand]
    public void AddZoomAtPlayhead()
    {
        var added = _timelineEditor.AddZoomSegment(Project, PlayheadPosition, TimeSpan.FromSeconds(3));
        SelectedZoom = added;
        ActiveTab = RightInspectorTab.ZoomEditor;
        RefreshDerivedState();
        ToastMessage = "Added 1.3× Classic zoom segment.";
    }

    [RelayCommand]
    public void AddHighlightMaskAtPlayhead()
    {
        var added = _timelineEditor.AddMaskSegment(Project, PlayheadPosition, TimeSpan.FromSeconds(4), MaskType.Highlight, 0.5);
        SelectedMask = added;
        ActiveTab = RightInspectorTab.MaskEditor;
        RefreshDerivedState();
        ToastMessage = "Added Highlight mask — drag bounds on canvas (M6 live overlay).";
    }

    [RelayCommand]
    public void AddSensitiveMaskAtPlayhead()
    {
        var added = _timelineEditor.AddMaskSegment(Project, PlayheadPosition, TimeSpan.FromSeconds(4), MaskType.SensitiveData, 0.5);
        SelectedMask = added;
        ActiveTab = RightInspectorTab.MaskEditor;
        RefreshDerivedState();
        ToastMessage = "Added Sensitive Data mask.";
    }

    [RelayCommand]
    public void SplitClipAtPlayhead()
    {
        if (_timelineEditor.SplitClipAtTimelinePosition(Project, PlayheadPosition))
        {
            RefreshDerivedState();
            ToastMessage = $"Split clip at {FormattedPlayhead}.";
        }
    }

    [RelayCommand]
    public void TogglePlayPause() => IsPlaying = !IsPlaying;

    [RelayCommand]
    public void SkipBackward()
    {
        PlayheadPosition = TimeSpan.FromSeconds(Math.Max(0, PlayheadPosition.TotalSeconds - 5));
        OnPropertyChanged(nameof(FormattedPlayhead));
    }

    [RelayCommand]
    public void SkipForward()
    {
        PlayheadPosition = TimeSpan.FromSeconds(Math.Min(Project.TotalDuration.TotalSeconds, PlayheadPosition.TotalSeconds + 5));
        OnPropertyChanged(nameof(FormattedPlayhead));
    }

    [RelayCommand]
    public void ZoomCanvasIn() => CanvasZoomPercent = Math.Min(250, CanvasZoomPercent + 15);

    [RelayCommand]
    public void ZoomCanvasOut() => CanvasZoomPercent = Math.Max(25, CanvasZoomPercent - 15);

    [RelayCommand]
    public void Undo() => _undoRedo.Undo();

    [RelayCommand]
    public void Redo() => _undoRedo.Redo();

    [RelayCommand]
    public void RemoveFillerWords()
    {
        var removed = _transcriptEditor.RemoveFillerWords(Project);
        RefreshDerivedState();
        ToastMessage = removed > TimeSpan.Zero
            ? $"Removed {removed.TotalSeconds:0.0}s — Ctrl+Z to undo"
            : "No filler words remaining.";
    }

    [RelayCommand]
    public void TightenPauses()
    {
        var removed = _transcriptEditor.TightenPauses(Project);
        RefreshDerivedState();
        ToastMessage = removed > TimeSpan.Zero
            ? $"Removed {removed.TotalSeconds:0.0}s — Ctrl+Z to undo"
            : "No long pauses remaining.";
    }

    [RelayCommand]
    public void ApplyPreset(PresetDefinition preset)
    {
        _presetService.ApplyPreset(preset, Project);
        RefreshDerivedState();
        ToastMessage = $"Applied preset: {preset.Name}";
    }

    [RelayCommand]
    public void CreatePreset()
    {
        if (string.IsNullOrWhiteSpace(NewPresetName))
        {
            return;
        }

        _presetService.CreateFromProject(NewPresetName, Project);
        NewPresetName = string.Empty;
        ReloadPresets();
        ToastMessage = "Created new preset.";
    }

    [RelayCommand]
    public void ResetPadding() => Project.Background.Padding = 64.0;

    [RelayCommand]
    public void ResetShadow() => Project.Shadow.Strength = 0.55;

    [RelayCommand]
    public void ResetCursorSize() => Project.Cursor.Size = 1.0;

    [RelayCommand]
    public void ResetInsetOpacity() => Project.Inset.Opacity = 0.6;

    [RelayCommand]
    public void ResetInsetPosition()
    {
        Project.Inset.OffsetX = 0.0;
        Project.Inset.OffsetY = 0.0;
    }

    [RelayCommand]
    public void ResetHighlightOpacity()
    {
        if (SelectedMask is not null)
        {
            SelectedMask.HighlightOpacity = 0.5;
        }
    }

    [RelayCommand]
    public void ToggleCommandMenu() => IsCommandMenuOpen = !IsCommandMenuOpen;

    [RelayCommand]
    public void OpenExportDialog() => IsExportDialogOpen = true;

    [RelayCommand]
    public void CloseExportDialog() => IsExportDialogOpen = false;

    [RelayCommand]
    public async Task ExportSrtAsync()
    {
        var outputPath = Path.Combine(_settingsService.Current.ProjectsDirectory, $"{Project.Name}.srt");
        var path = await _exportService.ExportAsync(Project, new ExportOptions
        {
            Format = ExportFormat.SrtSubtitles,
            OutputPath = outputPath
        });
        ExportStatusMessage = $"Exported subtitles to: {path}";
    }

    [RelayCommand]
    public async Task SaveProjectAsync()
    {
        var dir = Project.ProjectDirectory ?? Path.Combine(
            _settingsService.Current.ProjectsDirectory,
            $"{Project.Name}{Project.BundleExtension}");
        await _projectStore.SaveProjectAsync(Project, dir);
        ToastMessage = $"Saved {Project.DisplayFileName}";
    }

    [RelayCommand]
    public void NavigateBackToDashboard() => _navigationService.NavigateToDashboard();

    private void ReloadPresets()
    {
        Presets.Clear();
        foreach (var preset in _presetService.Presets)
        {
            Presets.Add(preset);
        }
    }

    private static string FormatTimecode(TimeSpan ts)
    {
        var clamped = ts < TimeSpan.Zero ? TimeSpan.Zero : ts;
        return $"{(int)clamped.TotalMinutes}:{clamped.Seconds:00}.{clamped.Milliseconds / 10:00}";
    }
}
