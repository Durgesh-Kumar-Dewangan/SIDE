using ScreenStudio.Core.Models;

namespace ScreenStudio.Core.Interfaces;

public interface IUndoableCommand
{
    string Description { get; }
    string? ToastMessage { get; }
    void Execute();
    void Undo();
}

public interface IUndoRedoService
{
    bool CanUndo { get; }
    bool CanRedo { get; }
    string? LastToastMessage { get; }
    event EventHandler? StateChanged;
    void Execute(IUndoableCommand command);
    void Undo();
    void Redo();
    void Clear();
}

public interface IProjectStore
{
    Task SaveProjectAsync(StudioProject project, string projectDirectory, CancellationToken cancellationToken = default);
    Task<StudioProject> LoadProjectAsync(string projectDirectory, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RecentProjectSummary>> ListRecentProjectsAsync(string rootDirectory, CancellationToken cancellationToken = default);
    Task MoveToTrashAsync(string projectDirectory, CancellationToken cancellationToken = default);
}

public interface IPresetService
{
    IReadOnlyList<PresetDefinition> Presets { get; }
    bool MatchesProject(PresetDefinition preset, StudioProject project);
    void ApplyPreset(PresetDefinition preset, StudioProject project);
    PresetDefinition CreateFromProject(string name, StudioProject project);
    void UpdateFromProject(Guid presetId, StudioProject project);
    void RenamePreset(Guid presetId, string newName);
    void DeletePreset(Guid presetId);
}

public interface ISettingsService
{
    AppSettings Current { get; }
    Task LoadAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default);
}

public interface IShortcutRegistry
{
    IReadOnlyList<ShortcutBinding> GetAllBindings();
    ShortcutBinding? FindById(string id);
}

public interface INavigationService
{
    void NavigateToDashboard();
    void NavigateToEditor(StudioProject project);
    void NavigateToSettings();
    void OpenRecordingBar();
    void OpenSpeakerNotes();
}

public sealed record CaptureDeviceInfo(string Id, string Name, bool IsDefault, int Width = 0, int Height = 0);
public sealed record RunningAppInfo(int ProcessId, string Name, string WindowTitle, bool IsSelected = false);

public interface ICaptureCoordinator
{
    bool IsRecording { get; }
    bool IsPaused { get; }
    IReadOnlyList<CaptureDeviceInfo> EnumerateDisplays();
    IReadOnlyList<RunningAppInfo> EnumerateWindows();
    Task StartRecordingAsync(RecordingConfiguration configuration, string outputDirectory, CancellationToken cancellationToken = default);
    Task PauseRecordingAsync(CancellationToken cancellationToken = default);
    Task ResumeRecordingAsync(CancellationToken cancellationToken = default);
    Task<string> StopRecordingAsync(CancellationToken cancellationToken = default);
    bool TryResizeTargetWindow(nint hwnd, int width, int height);
    bool TrySetDesktopIconsVisible(bool visible);
}

public interface IAudioCaptureService
{
    event EventHandler<double>? MicrophoneLevelChanged;
    IReadOnlyList<CaptureDeviceInfo> EnumerateMicrophones();
    IReadOnlyList<RunningAppInfo> EnumerateAudioApplications();
    bool SupportsPerAppLoopback { get; }
    Task StartMonitoringAsync(string? microphoneId, CancellationToken cancellationToken = default);
    Task StopMonitoringAsync(CancellationToken cancellationToken = default);
}

public interface ICameraCaptureService
{
    IReadOnlyList<CaptureDeviceInfo> EnumerateCameras();
    IReadOnlyList<string> GetSupportedResolutions(string cameraId);
    bool SupportsCutoutSegmentation { get; }
    Task StartPreviewAsync(string cameraId, string maxResolution, CancellationToken cancellationToken = default);
    Task StopPreviewAsync(CancellationToken cancellationToken = default);
}

public interface IRenderPipeline
{
    bool IsGpuInitialized { get; }
    Task InitializeAsync(CancellationToken cancellationToken = default);
    Task RenderPreviewFrameAsync(StudioProject project, TimeSpan position, CancellationToken cancellationToken = default);
}

public sealed record ExportProgress(double Fraction, TimeSpan Elapsed, string StatusMessage);

public interface IExportService
{
    Task<string> ExportAsync(
        StudioProject project,
        ExportOptions options,
        IProgress<ExportProgress>? progress = null,
        CancellationToken cancellationToken = default);

    string GenerateSrtSubtitles(StudioProject project);
    bool IsFfmpegAvailable(string ffmpegPath);
}
