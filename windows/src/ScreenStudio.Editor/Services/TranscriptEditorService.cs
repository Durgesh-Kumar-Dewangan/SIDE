using System.Text;
using ScreenStudio.Core.Models;

namespace ScreenStudio.Editor.Services;

/// <summary>
/// Transcript-driven non-destructive editing matching Screen Studio's observed behavior:
/// Remove N filler words, Tighten N pauses, Cut video (Delete), Cut transcript only (Ctrl+Delete), Restore.
/// </summary>
public sealed class TranscriptEditorService
{
    private readonly TimelineEditorService _timelineEditor;

    public TranscriptEditorService(TimelineEditorService timelineEditor)
    {
        _timelineEditor = timelineEditor;
    }

    public int CountActiveFillerWords(StudioProject project) =>
        project.TranscriptWords.Count(w => w.IsFillerWord && !w.IsCutFromVideo);

    public int CountActiveTightenablePauses(StudioProject project, double thresholdSeconds = 0.6) =>
        project.TranscriptPauses.Count(p => !p.IsTightened && p.Duration.TotalSeconds > thresholdSeconds);

    public TimeSpan RemoveFillerWords(StudioProject project)
    {
        ArgumentNullException.ThrowIfNull(project);
        var totalRemoved = TimeSpan.Zero;

        foreach (var word in project.TranscriptWords.Where(w => w.IsFillerWord && !w.IsCutFromVideo))
        {
            word.IsCutFromVideo = true;
            totalRemoved += _timelineEditor.RemoveSourceRange(project, word.Start, word.End);
        }

        return totalRemoved;
    }

    /// <summary>
    /// Shortens pauses longer than thresholdSeconds down to targetBreathSeconds (e.g., 1.9s -> 0.2s).
    /// </summary>
    public TimeSpan TightenPauses(StudioProject project, double thresholdSeconds = 0.6, double targetBreathSeconds = 0.2)
    {
        ArgumentNullException.ThrowIfNull(project);
        var totalRemoved = TimeSpan.Zero;
        var halfBreath = TimeSpan.FromSeconds(Math.Max(0.05, targetBreathSeconds / 2.0));

        foreach (var pause in project.TranscriptPauses.Where(p => !p.IsTightened && p.Duration.TotalSeconds > thresholdSeconds))
        {
            var cutStart = pause.Start + halfBreath;
            var cutEnd = pause.End - halfBreath;
            if (cutEnd > cutStart)
            {
                pause.IsTightened = true;
                totalRemoved += _timelineEditor.RemoveSourceRange(project, cutStart, cutEnd);
            }
        }

        return totalRemoved;
    }

    public TimeSpan CutWordsFromVideo(StudioProject project, IEnumerable<Guid> wordIds)
    {
        ArgumentNullException.ThrowIfNull(project);
        var idSet = wordIds.ToHashSet();
        var totalRemoved = TimeSpan.Zero;

        foreach (var word in project.TranscriptWords.Where(w => idSet.Contains(w.Id) && !w.IsCutFromVideo))
        {
            word.IsCutFromVideo = true;
            totalRemoved += _timelineEditor.RemoveSourceRange(project, word.Start, word.End);
        }

        return totalRemoved;
    }

    public int CutWordsFromTranscriptOnly(StudioProject project, IEnumerable<Guid> wordIds)
    {
        ArgumentNullException.ThrowIfNull(project);
        var idSet = wordIds.ToHashSet();
        var count = 0;

        foreach (var word in project.TranscriptWords.Where(w => idSet.Contains(w.Id)))
        {
            if (!word.IsCutFromTranscriptOnly)
            {
                word.IsCutFromTranscriptOnly = true;
                count++;
            }
        }

        return count;
    }

    public void RestoreWord(TranscriptWord word)
    {
        ArgumentNullException.ThrowIfNull(word);
        word.IsCutFromVideo = false;
        word.IsCutFromTranscriptOnly = false;
    }

    /// <summary>
    /// Generates standard .srt subtitle output excluding cut transcript/video words.
    /// </summary>
    public string ExportSrt(StudioProject project, int maxWordsPerCue = 8)
    {
        ArgumentNullException.ThrowIfNull(project);
        var visibleWords = project.TranscriptWords
            .Where(w => !w.IsCutFromVideo && !w.IsCutFromTranscriptOnly)
            .OrderBy(w => w.Start)
            .ToList();

        if (visibleWords.Count == 0)
        {
            return string.Empty;
        }

        var builder = new StringBuilder();
        var cueIndex = 1;

        for (var i = 0; i < visibleWords.Count; i += maxWordsPerCue)
        {
            var chunk = visibleWords.Skip(i).Take(maxWordsPerCue).ToList();
            var start = FormatSrtTimestamp(chunk[0].Start);
            var end = FormatSrtTimestamp(chunk[^1].End);
            var text = string.Join(' ', chunk.Select(w => w.Text));

            builder.AppendLine(cueIndex.ToString());
            builder.AppendLine($"{start} --> {end}");
            builder.AppendLine(text);
            builder.AppendLine();
            cueIndex++;
        }

        return builder.ToString();
    }

    private static string FormatSrtTimestamp(TimeSpan ts)
    {
        var clamped = ts < TimeSpan.Zero ? TimeSpan.Zero : ts;
        return $"{(int)clamped.TotalHours:00}:{clamped.Minutes:00}:{clamped.Seconds:00},{clamped.Milliseconds:000}";
    }
}
