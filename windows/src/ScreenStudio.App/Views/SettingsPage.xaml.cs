using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using ScreenStudio.App.ViewModels;

namespace ScreenStudio.App.Views;

public sealed partial class SettingsPage : Page
{
    public SettingsViewModel ViewModel { get; }

    public SettingsPage()
    {
        ViewModel = App.AppHost.Services.GetRequiredService<SettingsViewModel>();
        InitializeComponent();
    }
}
