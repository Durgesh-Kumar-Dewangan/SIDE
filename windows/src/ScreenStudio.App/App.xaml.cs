using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.UI.Xaml;
using ScreenStudio.App.Services;
using ScreenStudio.App.ViewModels;
using ScreenStudio.Audio.Services;
using ScreenStudio.Camera.Services;
using ScreenStudio.Capture.Services;
using ScreenStudio.Core.Interfaces;
using ScreenStudio.Core.Services;
using ScreenStudio.Editor.Services;
using ScreenStudio.Effects.Engine;
using ScreenStudio.Export.Services;
using ScreenStudio.Rendering.Services;

namespace ScreenStudio.App;

public partial class App : Application
{
    public static IHost AppHost { get; private set; } = null!;
    public static MainWindow? MainWindowInstance { get; private set; }

    public App()
    {
        InitializeComponent();

        AppHost = Host.CreateDefaultBuilder()
            .ConfigureServices(ConfigureServices)
            .Build();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        // Pure domain, editor & effects services
        services.AddSingleton<IUndoRedoService, UndoRedoService>();
        services.AddSingleton<IPresetService, PresetService>();
        services.AddSingleton<ISettingsService, SettingsService>();
        services.AddSingleton<IShortcutRegistry, ShortcutRegistry>();
        services.AddSingleton<IProjectStore, ProjectStore>();
        services.AddSingleton<TimelineEditorService>();
        services.AddSingleton<TranscriptEditorService>();
        services.AddSingleton<EffectsEngine>();

        // Windows platform services (contracts ready; hardware engines scheduled Milestones 2-7)
        services.AddSingleton<ICaptureCoordinator, WindowsCaptureCoordinator>();
        services.AddSingleton<IAudioCaptureService, WasapiAudioCaptureService>();
        services.AddSingleton<ICameraCaptureService, MediaCaptureCameraService>();
        services.AddSingleton<IRenderPipeline, Direct3DRenderPipeline>();
        services.AddSingleton<IExportService, FfmpegExportService>();

        // App shell navigation
        services.AddSingleton<NavigationService>();
        services.AddSingleton<INavigationService>(sp => sp.GetRequiredService<NavigationService>());

        // ViewModels
        services.AddSingleton<ShellViewModel>();
        services.AddSingleton<DashboardViewModel>();
        services.AddSingleton<EditorViewModel>();
        services.AddSingleton<SettingsViewModel>();
        services.AddTransient<RecordingBarViewModel>();
        services.AddTransient<SpeakerNotesViewModel>();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        MainWindowInstance = new MainWindow(
            AppHost.Services.GetRequiredService<ShellViewModel>(),
            AppHost.Services.GetRequiredService<NavigationService>());
        MainWindowInstance.Activate();
    }
}
