using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ScreenStudio.Core.Interfaces;
using ScreenStudio.Core.Models;

namespace ScreenStudio.App.ViewModels;

public sealed partial class SettingsViewModel : ObservableObject
{
    private readonly ISettingsService _settingsService;
    private readonly IExportService _exportService;
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private string _projectsDirectory = string.Empty;

    [ObservableProperty]
    private string _globalRecordShortcut = "Ctrl+Shift+R";

    [ObservableProperty]
    private string _ffmpegExecutablePath = "ffmpeg";

    [ObservableProperty]
    private bool _analyticsOptOut = true;

    [ObservableProperty]
    private bool _crashRecoveryEnabled = true;

    [ObservableProperty]
    private int _defaultCountdownSeconds = 3;

    [ObservableProperty]
    private bool _defaultHideDesktopIcons = true;

    [ObservableProperty]
    private string _unsplashApiKey = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public bool IsFfmpegDetected => _exportService.IsFfmpegAvailable(FfmpegExecutablePath);

    public SettingsViewModel(
        ISettingsService settingsService,
        IExportService exportService,
        INavigationService navigationService)
    {
        _settingsService = settingsService;
        _exportService = exportService;
        _navigationService = navigationService;
        LoadFromCurrent();
    }

    private void LoadFromCurrent()
    {
        var s = _settingsService.Current;
        ProjectsDirectory = s.ProjectsDirectory;
        GlobalRecordShortcut = s.GlobalRecordShortcut;
        FfmpegExecutablePath = s.FfmpegExecutablePath;
        AnalyticsOptOut = s.AnalyticsOptOut;
        CrashRecoveryEnabled = s.CrashRecoveryEnabled;
        DefaultCountdownSeconds = s.DefaultCountdownSeconds;
        DefaultHideDesktopIcons = s.DefaultHideDesktopIcons;
        UnsplashApiKey = s.UnsplashApiKey ?? string.Empty;
        OnPropertyChanged(nameof(IsFfmpegDetected));
    }

    [RelayCommand]
    public async Task SaveAsync()
    {
        var updated = new AppSettings
        {
            ProjectsDirectory = ProjectsDirectory,
            GlobalRecordShortcut = GlobalRecordShortcut,
            FfmpegExecutablePath = FfmpegExecutablePath,
            AnalyticsOptOut = AnalyticsOptOut,
            CrashRecoveryEnabled = CrashRecoveryEnabled,
            DefaultCountdownSeconds = DefaultCountdownSeconds,
            DefaultHideDesktopIcons = DefaultHideDesktopIcons,
            UnsplashApiKey = string.IsNullOrWhiteSpace(UnsplashApiKey) ? null : UnsplashApiKey.Trim()
        };

        await _settingsService.SaveAsync(updated);
        OnPropertyChanged(nameof(IsFfmpegDetected));
        StatusMessage = "Settings saved locally.";
    }

    [RelayCommand]
    public void NavigateBack() => _navigationService.NavigateToDashboard();
}
