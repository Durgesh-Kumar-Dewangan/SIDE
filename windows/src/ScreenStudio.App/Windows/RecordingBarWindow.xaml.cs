using Microsoft.UI.Xaml;
using ScreenStudio.App.ViewModels;
using ScreenStudio.Core.Enums;

namespace ScreenStudio.App.Windows;

public sealed partial class RecordingBarWindow : Window
{
    public RecordingBarViewModel ViewModel { get; }

    public RecordingBarWindow(RecordingBarViewModel viewModel)
    {
        ViewModel = viewModel;
        InitializeComponent();
        ExtendsContentIntoTitleBar = true;
    }

    private void OnCloseClicked(object sender, RoutedEventArgs e) => Close();
    private void OnDisplayClicked(object sender, RoutedEventArgs e) => ViewModel.SetMode(CaptureMode.Display);
    private void OnWindowClicked(object sender, RoutedEventArgs e) => ViewModel.SetMode(CaptureMode.Window);
    private void OnAreaClicked(object sender, RoutedEventArgs e) => ViewModel.SetMode(CaptureMode.Area);
    private void OnDeviceClicked(object sender, RoutedEventArgs e) => ViewModel.SetMode(CaptureMode.Device);
}
