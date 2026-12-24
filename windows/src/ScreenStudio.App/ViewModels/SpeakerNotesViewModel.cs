using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ScreenStudio.Core.Models;

namespace ScreenStudio.App.ViewModels;

public sealed partial class SpeakerNotesViewModel : ObservableObject
{
    private const double DefaultFontSize = 16.0;

    [ObservableProperty]
    private string _notesText = "Enter your script or talking points here.\n\nThis window requests WDA_EXCLUDEFROMCAPTURE so it stays invisible inside recordings on Windows 10 (2004+) and Windows 11.";

    [ObservableProperty]
    private bool _isAutoScrolling;

    [ObservableProperty]
    private double _prompterSpeed = 1.0;

    [ObservableProperty]
    private double _notepadOpacity = 0.90;

    [ObservableProperty]
    private double _fontSize = DefaultFontSize;

    [RelayCommand]
    public void ToggleAutoScroll() => IsAutoScrolling = !IsAutoScrolling;

    [RelayCommand]
    public void ResetFontSize() => FontSize = DefaultFontSize;

    public SpeakerNotesSettings ToModel() => new()
    {
        NotesText = NotesText,
        IsAutoScrolling = IsAutoScrolling,
        PrompterSpeed = PrompterSpeed,
        NotepadOpacity = NotepadOpacity,
        FontSize = FontSize
    };
}
