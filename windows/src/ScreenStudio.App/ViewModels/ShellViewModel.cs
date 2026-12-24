using CommunityToolkit.Mvvm.ComponentModel;
using ScreenStudio.Core.Enums;

namespace ScreenStudio.App.ViewModels;

public sealed partial class ShellViewModel : ObservableObject
{
    [ObservableProperty]
    private AppPage _activePage = AppPage.Dashboard;

    [ObservableProperty]
    private string _windowTitle = "Surface Studio";
}
