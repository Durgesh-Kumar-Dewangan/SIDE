using ScreenStudio.Core.Enums;
using ScreenStudio.Core.Interfaces;
using ScreenStudio.Core.Models;
using ScreenStudio.Core.Services;
using ScreenStudio.Editor.Services;
using ScreenStudio.Effects.Engine;
using Xunit;

namespace ScreenStudio.Tests;

public sealed class CoreAndEditorTests
{
    private sealed class CounterCommand : IUndoableCommand
    {
        private readonly Action _execute;
        private readonly Action _undo;

        public string Description => "Increment counter";
        public string? ToastMessage => "Changed counter — Ctrl+Z to undo";

        public CounterCommand(Action execute, Action undo)
        {
            _execute = execute;
            _undo = undo;
        }

        public void Execute() => _execute();
        public void Undo() => _undo();
    }

    [Fact]
    public void UndoRedoService_ExecutesUndoesAndRedoesCorrectly()
    {
        var service = new UndoRedoService();
        var value = 0;

        service.Execute(new CounterCommand(() => value += 5, () => value -= 5));
        Assert.Equal(5, value);
        Assert.True(service.CanUndo);
        Assert.False(service.CanRedo);

        service.Undo();
        Assert.Equal(0, value);
        Assert.False(service.CanUndo);
        Assert.True(service.CanRedo);

        service.Redo();
        Assert.Equal(5, value);
    }

    [Fact]
    public void PresetService_MatchesProjectAfterApply_AndRequiresManualUpdate()
    {
        var presetService = new PresetService();
        var project = new StudioProject();
        var targetPreset = presetService.Presets[1];

        Assert.False(presetService.MatchesProject(targetPreset, project));
        presetService.ApplyPreset(targetPreset, project);
        Assert.True(presetService.MatchesProject(targetPreset, project));

        // Modifying project breaks match without auto-updating preset.
        project.Background.Padding = 123;
        Assert.False(presetService.MatchesProject(targetPreset, project));
    }

    [Fact]
    public void TimelineEditor_SplitsClipAndComputesCutJunctionBadges()
    {
        var editor = new TimelineEditorService();
        var project = new StudioProject
        {
            Clips =
            [
                new TimelineClip { SourceStart = TimeSpan.Zero, SourceEnd = TimeSpan.FromSeconds(10) }
            ]
        };

        var split = editor.SplitClipAtTimelinePosition(project, TimeSpan.FromSeconds(4));
        Assert.True(split);
        Assert.Equal(2, project.Clips.Count);

        var removed = editor.RemoveSourceRange(project, TimeSpan.FromSeconds(4), TimeSpan.FromSeconds(5.5));
        Assert.Equal(TimeSpan.FromSeconds(1.5), removed);

        var junctions = editor.ComputeCutJunctions(project.Clips);
        Assert.Single(junctions);
        Assert.Equal(TimeSpan.FromSeconds(1.5), junctions[0].RemovedDuration);
    }

    [Fact]
    public void TranscriptEditor_RemovesFillerTightensPausesAndExportsSrt()
    {
        var timeline = new TimelineEditorService();
        var transcript = new TranscriptEditorService(timeline);
        var project = new StudioProject
        {
            Clips = [new TimelineClip { SourceStart = TimeSpan.Zero, SourceEnd = TimeSpan.FromSeconds(10) }],
            TranscriptWords =
            [
                new TranscriptWord { Text = "Hello", Start = TimeSpan.FromSeconds(0.5), End = TimeSpan.FromSeconds(1.0) },
                new TranscriptWord { Text = "um", Start = TimeSpan.FromSeconds(1.1), End = TimeSpan.FromSeconds(1.5), IsFillerWord = true },
                new TranscriptWord { Text = "world", Start = TimeSpan.FromSeconds(1.6), End = TimeSpan.FromSeconds(2.1) }
            ],
            TranscriptPauses =
            [
                new TranscriptPause { Start = TimeSpan.FromSeconds(2.2), End = TimeSpan.FromSeconds(4.1) }
            ]
        };

        Assert.Equal(1, transcript.CountActiveFillerWords(project));
        var fillerRemoved = transcript.RemoveFillerWords(project);
        Assert.Equal(TimeSpan.FromSeconds(0.4), fillerRemoved);

        var pauseRemoved = transcript.TightenPauses(project, thresholdSeconds: 0.6, targetBreathSeconds: 0.2);
        Assert.InRange(pauseRemoved.TotalSeconds, 1.69, 1.71);

        var srt = transcript.ExportSrt(project);
        Assert.Contains("Hello world", srt);
        Assert.DoesNotContain(" um ", srt);
    }

    [Fact]
    public void EffectsEngine_SmoothsCursorEvaluatesZoomAndSolvesLayouts()
    {
        var engine = new EffectsEngine();
        var samples = new List<CursorTelemetrySample>
        {
            new() { X = 0, Y = 0 },
            new() { X = 100, Y = 100 }
        };

        var smoothed = engine.SmoothCursorPath(samples, smoothingFactor: 0.5);
        Assert.Equal(2, smoothed.Count);
        Assert.Equal(50.0, smoothed[1].X, precision: 3);

        var zoom = new ZoomSegment
        {
            Start = TimeSpan.Zero,
            End = TimeSpan.FromSeconds(4),
            Level = 2.0,
            InstantAnimation = false
        };
        Assert.Equal(2.0, engine.EvaluateZoomLevel(zoom, TimeSpan.FromSeconds(2)), precision: 2);

        var overlay = engine.SolveLayoutGeometry(CameraLayoutMode.CameraOverlay, CameraAnchorPosition.BottomRight, hideCamera: false, isVerticalCanvas: false);
        Assert.Equal(1.0, overlay.CameraOpacity);
        Assert.True(overlay.CameraRect.X > 0.5);
        Assert.True(overlay.CameraRect.Y > 0.5);
    }
}
