using ScreenStudio.Core.Enums;
using ScreenStudio.Core.Models;

namespace ScreenStudio.Editor.Services;

/// <summary>
/// Non-destructive timeline editing operations for Clip, Zoom, and Mask tracks.
/// </summary>
public sealed class TimelineEditorService
{
    public IReadOnlyList<CutJunction> ComputeCutJunctions(IReadOnlyList<TimelineClip> clips)
    {
        ArgumentNullException.ThrowIfNull(clips);
        var junctions = new List<CutJunction>();
        var timelineCursor = TimeSpan.Zero;

        for (var i = 0; i < clips.Count; i++)
        {
            var current = clips[i];
            timelineCursor += current.OutputDuration;

            if (i + 1 < clips.Count)
            {
                var next = clips[i + 1];
                var gap = next.SourceStart - current.SourceEnd;
                if (gap > TimeSpan.FromMilliseconds(50))
                {
                    junctions.Add(new CutJunction(current.Id, timelineCursor, gap));
                }
            }
        }

        return junctions;
    }

    public bool SplitClipAtTimelinePosition(StudioProject project, TimeSpan timelinePosition)
    {
        ArgumentNullException.ThrowIfNull(project);
        var cursor = TimeSpan.Zero;

        for (var i = 0; i < project.Clips.Count; i++)
        {
            var clip = project.Clips[i];
            var endCursor = cursor + clip.OutputDuration;

            if (timelinePosition > cursor + TimeSpan.FromMilliseconds(100) &&
                timelinePosition < endCursor - TimeSpan.FromMilliseconds(100))
            {
                var offsetOutput = timelinePosition - cursor;
                var offsetSource = TimeSpan.FromSeconds(offsetOutput.TotalSeconds * clip.PlaybackSpeed);
                var splitSource = clip.SourceStart + offsetSource;

                var rightClip = new TimelineClip
                {
                    Label = clip.Label,
                    SourceStart = splitSource,
                    SourceEnd = clip.SourceEnd,
                    PlaybackSpeed = clip.PlaybackSpeed
                };

                clip.SourceEnd = splitSource;
                project.Clips.Insert(i + 1, rightClip);
                project.ModifiedAt = DateTimeOffset.UtcNow;
                return true;
            }

            cursor = endCursor;
        }

        return false;
    }

    public TimeSpan RemoveSourceRange(StudioProject project, TimeSpan sourceStart, TimeSpan sourceEnd)
    {
        ArgumentNullException.ThrowIfNull(project);
        if (sourceEnd <= sourceStart)
        {
            return TimeSpan.Zero;
        }

        var updated = new List<TimelineClip>();
        var removedTotal = TimeSpan.Zero;

        foreach (var clip in project.Clips)
        {
            // No overlap
            if (sourceEnd <= clip.SourceStart || sourceStart >= clip.SourceEnd)
            {
                updated.Add(clip);
                continue;
            }

            var cutStart = sourceStart > clip.SourceStart ? sourceStart : clip.SourceStart;
            var cutEnd = sourceEnd < clip.SourceEnd ? sourceEnd : clip.SourceEnd;
            removedTotal += cutEnd - cutStart;

            if (cutStart > clip.SourceStart)
            {
                updated.Add(new TimelineClip
                {
                    Id = clip.Id,
                    Label = clip.Label,
                    SourceStart = clip.SourceStart,
                    SourceEnd = cutStart,
                    PlaybackSpeed = clip.PlaybackSpeed
                });
            }

            if (cutEnd < clip.SourceEnd)
            {
                updated.Add(new TimelineClip
                {
                    Label = clip.Label,
                    SourceStart = cutEnd,
                    SourceEnd = clip.SourceEnd,
                    PlaybackSpeed = clip.PlaybackSpeed
                });
            }
        }

        project.Clips = updated;
        project.ModifiedAt = DateTimeOffset.UtcNow;
        return removedTotal;
    }

    public ZoomSegment AddZoomSegment(
        StudioProject project,
        TimeSpan start,
        TimeSpan duration,
        ZoomStyle style = ZoomStyle.Classic,
        double level = 1.3)
    {
        ArgumentNullException.ThrowIfNull(project);
        var segment = new ZoomSegment
        {
            Start = start,
            End = start + (duration > TimeSpan.Zero ? duration : TimeSpan.FromSeconds(3)),
            Style = style,
            Level = Math.Clamp(level, 1.0, 4.0),
            PositionMode = ZoomPositionMode.Auto
        };

        project.ZoomSegments.Add(segment);
        project.ZoomSegments = project.ZoomSegments.OrderBy(z => z.Start).ToList();
        project.ModifiedAt = DateTimeOffset.UtcNow;
        return segment;
    }

    public MaskSegment AddMaskSegment(
        StudioProject project,
        TimeSpan start,
        TimeSpan duration,
        MaskType type = MaskType.Highlight,
        double highlightOpacity = 0.5)
    {
        ArgumentNullException.ThrowIfNull(project);
        var segment = new MaskSegment
        {
            Start = start,
            End = start + (duration > TimeSpan.Zero ? duration : TimeSpan.FromSeconds(4)),
            Type = type,
            HighlightOpacity = Math.Clamp(highlightOpacity, 0.0, 1.0)
        };

        project.MaskSegments.Add(segment);
        project.MaskSegments = project.MaskSegments.OrderBy(m => m.Start).ToList();
        project.ModifiedAt = DateTimeOffset.UtcNow;
        return segment;
    }
}
