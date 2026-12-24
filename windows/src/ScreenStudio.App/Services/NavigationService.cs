using ScreenStudio.App.Windows;
using ScreenStudio.Core.Interfaces;
using ScreenStudio.Core.Models;

namespace ScreenStudio.App.Services;

public sealed class NavigationService : INavigationService
{
    private RecordingBarWindow? _recordingBarWindow;
    private SpeakerNotesWindow? _speakerNotesWindow;

    public event Action? DashboardRequested;
    public event Action<StudioProject>? EditorRequested;
    public event Action? SettingsRequested;

    public void NavigateToDashboard() => DashboardRequested?.Invoke();

    public void NavigateToEditor(StudioProject project)
    {
        ArgumentNullException.ThrowIfNull(project);
        EditorRequested?.Invoke(project);
    }

    public void NavigateToSettings() => SettingsRequested?.Invoke();

    public void OpenRecordingBar()
    {
        if (_recordingBarWindow is null)
        {
            var vm = (ViewModels.RecordingBarViewModel)App.AppHost.Services.GetService(typeof(ViewModels.RecordingBarViewModel))!;
            _recordingBarWindow = new RecordingBarWindow(vm);
            _recordingBarWindow.Closed += (_, _) => _recordingBarWindow = null;
        }
        _recordingBarWindow.Activate();
    }

    public void OpenSpeakerNotes()
    {
        if (_speakerNotesWindow is null)
        {
            var vm = (ViewModels.SpeakerNotesViewModel)App.AppHost.Services.GetService(typeof(ViewModels.SpeakerNotesViewModel))!;
            _speakerNotesWindow = new SpeakerNotesWindow(vm);
            _speakerNotesWindow.Closed += (_, _) => _speakerNotesWindow = null;
        }
        _speakerNotesWindow.Activate();
    }
}
