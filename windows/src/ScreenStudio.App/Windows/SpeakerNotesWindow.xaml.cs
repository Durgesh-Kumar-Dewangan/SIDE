using System.Runtime.InteropServices;
using Microsoft.UI.Xaml;
using ScreenStudio.App.ViewModels;
using WinRT.Interop;

namespace ScreenStudio.App.Windows;

public sealed partial class SpeakerNotesWindow : Window
{
    private const uint WdaExcludeFromCapture = 0x00000011;

    [DllImport("user32.dll")]
    private static extern bool SetWindowDisplayAffinity(nint hWnd, uint dwAffinity);

    public SpeakerNotesViewModel ViewModel { get; }

    public SpeakerNotesWindow(SpeakerNotesViewModel viewModel)
    {
        ViewModel = viewModel;
        InitializeComponent();
        ExtendsContentIntoTitleBar = true;

        // Exclude teleprompter window from screen captures on Windows 10 (2004+) / Windows 11.
        if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 19041))
        {
            var hwnd = WindowNative.GetWindowHandle(this);
            SetWindowDisplayAffinity(hwnd, WdaExcludeFromCapture);
        }
    }
}
