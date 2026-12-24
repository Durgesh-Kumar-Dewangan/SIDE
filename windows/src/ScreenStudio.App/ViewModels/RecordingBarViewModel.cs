using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ScreenStudio.Core.Enums;
using ScreenStudio.Core.Interfaces;
using ScreenStudio.Core.Models;

namespace ScreenStudio.App.ViewModels;

public sealed partial class RecordingBarViewModel : ObservableObject
{
    private readonly ICaptureCoordinator _captureCoordinator;
    private readonly IAudioCaptureService _audioService;
    private readonly ICameraCaptureService _cameraService;
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private CaptureMode _selectedMode = CaptureMode.Window;

    [ObservableProperty]
    private string _selectedCameraLabel = "No camera";

    [ObservableProperty]
    private string _selectedMicLabel = "No microphone";

    [ObservableProperty]
    private string _selectedSystemAudioLabel = "No system audio";

    [ObservableProperty]
    private bool _hideCameraPreview;

    [ObservableProperty]
    private bool _reduceNoiseAndNormalize;

    [ObservableProperty]
    private bool _disableAutoGainControl;

    [ObservableProperty]
    private bool _hideDesktopIcons = true;

    [ObservableProperty]
    private double _microphoneLevel;

    [ObservableProperty]
    private string _statusNotice = "Capture engine scheduled for Milestone 2 (Windows Graphics Capture).";

    public bool SupportsPerAppLoopback => _audioService.SupportsPerAppLoopback;

    public RecordingBarViewModel(
        ICaptureCoordinator captureCoordinator,
        IAudioCaptureService audioService,
        ICameraCaptureService cameraService,
        INavigationService navigationService)
    {
        _captureCoordinator = captureCoordinator;
        _audioService = audioService;
        _cameraService = cameraService;
        _navigationService = navigationService;

        _audioService.MicrophoneLevelChanged += (_, level) => MicrophoneLevel = level;
    }

    [RelayCommand]
    public void SetMode(CaptureMode mode)
    {
        SelectedMode = mode;
        StatusNotice = mode == CaptureMode.Device
            ? "iOS USB Device mode is unavailable natively on Windows (see KNOWN_ISSUES.md)."
            : $"Selected mode: {mode}. Live capture engine starts in Milestone 2.";
    }

    [RelayCommand]
    public void OpenSpeakerNotes() => _navigationService.OpenSpeakerNotes();

    [RelayCommand]
    public void OpenSettings() => _navigationService.NavigateToSettings();

    [RelayCommand]
    public async Task StartRecordingAsync()
    {
        try
        {
            var config = new RecordingConfiguration
            {
                Mode = SelectedMode,
                HideCameraPreview = HideCameraPreview,
                ReduceNoiseAndNormalize = ReduceNoiseAndNormalize,
                DisableAutoGainControl = DisableAutoGainControl,
                HideDesktopIcons = HideDesktopIcons
            };
            await _captureCoordinator.StartRecordingAsync(config, Path.GetTempPath());
        }
        catch (NotSupportedException ex)
        {
            StatusNotice = ex.Message;
        }
    }
}
