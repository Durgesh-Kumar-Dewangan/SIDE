using ScreenStudio.Core.Enums;
using ScreenStudio.Core.Models;

namespace ScreenStudio.Effects.Engine;

public sealed record CameraFrameGeometry(
    Rect2D ScreenRect,
    Rect2D CameraRect,
    double CameraOpacity,
    double CameraCornerRadiusNormalized);

/// <summary>
/// Pure math & physics evaluator for non-destructive cursor effects, smooth zooms,
/// camera layouts, 8-dot perimeter anchoring, and mask bounds.
/// </summary>
public sealed class EffectsEngine
{
    /// <summary>
    /// Smoothly damps raw cursor samples using exponential moving average smoothing.
    /// </summary>
    public IReadOnlyList<Point2D> SmoothCursorPath(IReadOnlyList<CursorTelemetrySample> samples, double smoothingFactor)
    {
        ArgumentNullException.ThrowIfNull(samples);
        if (samples.Count == 0)
        {
            return [];
        }

        var alpha = Math.Clamp(1.0 - smoothingFactor, 0.05, 1.0);
        var result = new List<Point2D>(samples.Count);
        var currentX = samples[0].X;
        var currentY = samples[0].Y;
        result.Add(new Point2D(currentX, currentY));

        for (var i = 1; i < samples.Count; i++)
        {
            currentX += (samples[i].X - currentX) * alpha;
            currentY += (samples[i].Y - currentY) * alpha;
            result.Add(new Point2D(currentX, currentY));
        }

        return result;
    }

    /// <summary>
    /// Evaluates cursor position at the end of a video when LoopCursorPosition is enabled,
    /// smoothly returning the cursor back to its starting coordinate.
    /// </summary>
    public Point2D EvaluateLoopedCursorPosition(
        Point2D currentPosition,
        Point2D startPosition,
        TimeSpan currentTime,
        TimeSpan totalDuration,
        double loopDurationSeconds)
    {
        if (loopDurationSeconds <= 0 || totalDuration.TotalSeconds <= loopDurationSeconds)
        {
            return currentPosition;
        }

        var remaining = (totalDuration - currentTime).TotalSeconds;
        if (remaining >= loopDurationSeconds)
        {
            return currentPosition;
        }

        var t = 1.0 - Math.Clamp(remaining / loopDurationSeconds, 0.0, 1.0);
        var eased = SmoothStep(t);
        return new Point2D(
            Lerp(currentPosition.X, startPosition.X, eased),
            Lerp(currentPosition.Y, startPosition.Y, eased));
    }

    /// <summary>
    /// Computes idle cursor fade opacity based on time since last pointer motion.
    /// </summary>
    public double EvaluateCursorOpacity(CursorSettings settings, double secondsSinceLastMove)
    {
        if (settings.HideCursor)
        {
            return 0.0;
        }

        if (!settings.HideCursorIfNotMoving)
        {
            return 1.0;
        }

        const double idleThreshold = 1.5;
        const double fadeDuration = 0.4;
        if (secondsSinceLastMove <= idleThreshold)
        {
            return 1.0;
        }

        var progress = Math.Clamp((secondsSinceLastMove - idleThreshold) / fadeDuration, 0.0, 1.0);
        return 1.0 - progress;
    }

    /// <summary>
    /// Evaluates zoom scale factor using damped ease-in-out or instant jump.
    /// </summary>
    public double EvaluateZoomLevel(ZoomSegment segment, TimeSpan currentTime, double transitionSeconds = 0.35)
    {
        ArgumentNullException.ThrowIfNull(segment);
        if (currentTime < segment.Start || currentTime > segment.End)
        {
            return 1.0;
        }

        if (segment.InstantAnimation || transitionSeconds <= 0)
        {
            return segment.Level;
        }

        var elapsed = (currentTime - segment.Start).TotalSeconds;
        var remaining = (segment.End - currentTime).TotalSeconds;
        var effectiveTransition = Math.Min(transitionSeconds, segment.Duration.TotalSeconds / 2.0);

        if (effectiveTransition <= 0.001)
        {
            return segment.Level;
        }

        var enterT = Math.Clamp(elapsed / effectiveTransition, 0.0, 1.0);
        var exitT = Math.Clamp(remaining / effectiveTransition, 0.0, 1.0);
        var blend = SmoothStep(Math.Min(enterT, exitT));
        return Lerp(1.0, segment.Level, blend);
    }

    /// <summary>
    /// Solves normalized screen and webcam bounding rectangles for all 5 documented layouts.
    /// </summary>
    public CameraFrameGeometry SolveLayoutGeometry(
        CameraLayoutMode layout,
        CameraAnchorPosition anchor,
        bool hideCamera,
        bool isVerticalCanvas)
    {
        if (hideCamera || layout == CameraLayoutMode.ScreenOnly)
        {
            return new CameraFrameGeometry(
                new Rect2D(0.06, 0.06, 0.88, 0.88),
                new Rect2D(0.75, 0.72, 0.18, 0.20),
                0.0,
                0.15);
        }

        return layout switch
        {
            CameraLayoutMode.FullscreenCamera => new CameraFrameGeometry(
                new Rect2D(0.0, 0.0, 0.0, 0.0),
                new Rect2D(0.0, 0.0, 1.0, 1.0),
                1.0,
                0.0),

            CameraLayoutMode.SplitScreen when isVerticalCanvas => new CameraFrameGeometry(
                new Rect2D(0.05, 0.05, 0.90, 0.50),
                new Rect2D(0.05, 0.57, 0.90, 0.38),
                1.0,
                0.08),

            CameraLayoutMode.SplitScreen => new CameraFrameGeometry(
                new Rect2D(0.04, 0.08, 0.60, 0.84),
                new Rect2D(0.66, 0.08, 0.30, 0.84),
                1.0,
                0.08),

            CameraLayoutMode.CameraCutout => new CameraFrameGeometry(
                new Rect2D(0.06, 0.06, 0.88, 0.88),
                ResolveAnchorRect(anchor, 0.26, 0.36, margin: 0.02),
                1.0,
                0.0),

            _ => new CameraFrameGeometry(
                new Rect2D(0.06, 0.06, 0.88, 0.88),
                ResolveAnchorRect(anchor, 0.22, 0.28, margin: 0.05),
                1.0,
                0.16)
        };
    }

    /// <summary>
    /// Computes normalized rectangle for the 8-dot perimeter camera anchor grid (no center dot).
    /// </summary>
    public Rect2D ResolveAnchorRect(CameraAnchorPosition anchor, double width, double height, double margin = 0.05)
    {
        var x = anchor switch
        {
            CameraAnchorPosition.TopLeft or CameraAnchorPosition.MiddleLeft or CameraAnchorPosition.BottomLeft => margin,
            CameraAnchorPosition.TopCenter or CameraAnchorPosition.BottomCenter => (1.0 - width) / 2.0,
            _ => 1.0 - width - margin
        };

        var y = anchor switch
        {
            CameraAnchorPosition.TopLeft or CameraAnchorPosition.TopCenter or CameraAnchorPosition.TopRight => margin,
            CameraAnchorPosition.MiddleLeft or CameraAnchorPosition.MiddleRight => (1.0 - height) / 2.0,
            _ => 1.0 - height - margin
        };

        return new Rect2D(x, y, width, height);
    }

    private static double Lerp(double a, double b, double t) => a + ((b - a) * t);

    private static double SmoothStep(double t)
    {
        var c = Math.Clamp(t, 0.0, 1.0);
        return c * c * (3.0 - (2.0 * c));
    }
}
