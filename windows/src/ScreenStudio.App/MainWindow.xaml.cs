using Microsoft.UI.Xaml;
using ScreenStudio.App.Services;
using ScreenStudio.App.ViewModels;
using ScreenStudio.App.Views;
using ScreenStudio.Core.Enums;
using ScreenStudio.Core.Models;

namespace ScreenStudio.App;

public sealed partial class MainWindow : Window
{
    private readonly ShellViewModel _shellViewModel;
    private readonly NavigationService _navigationService;

    public MainWindow(ShellViewModel shellViewModel, NavigationService navigationService)
    {
        InitializeComponent();
        _shellViewModel = shellViewModel;
        _navigationService = navigationService;

        ExtendsContentIntoTitleBar = true;

        _navigationService.DashboardRequested += OnDashboardRequested;
        _navigationService.EditorRequested += OnEditorRequested;
        _navigationService.SettingsRequested += OnSettingsRequested;

        OnDashboardRequested();
    }

    private void OnDashboardRequested()
    {
        _shellViewModel.ActivePage = AppPage.Dashboard;
        ContentFrame.Navigate(typeof(DashboardPage));
    }

    private void OnEditorRequested(StudioProject project)
    {
        _shellViewModel.ActivePage = AppPage.Editor;
        ContentFrame.Navigate(typeof(EditorPage), project);
    }

    private void OnSettingsRequested()
    {
        _shellViewModel.ActivePage = AppPage.Settings;
        ContentFrame.Navigate(typeof(SettingsPage));
    }
}
