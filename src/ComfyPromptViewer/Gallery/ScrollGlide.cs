using System;
using Avalonia;
using Avalonia.Controls;

namespace ComfyPromptViewer;

// Moves a ScrollViewer to an offset over a few frames, so a wheel notch glides instead of jumping.
internal sealed class ScrollGlide(ScrollViewer viewer)
{
    // Share of the remaining distance covered per second, compounding: 95% of a notch takes 150 ms.
    private const double Rate = 20;
    private const double FirstFrameSeconds = 1.0 / 60;
    private const double LongestFrameSeconds = 0.05;

    private double _target;
    private double _lastOffset;
    private TimeSpan? _lastFrameTime;
    private bool _isGliding;
    private bool _isFrameQueued;

    // Off, By and To move there at once.
    public bool IsSmooth { get; set; }

    // Notches arriving mid-glide add up. One in the other direction starts from what is on screen.
    public void By(double distance)
    {
        var current = viewer.Offset.Y;
        var continues = _isGliding && Math.Sign(_target - current) == Math.Sign(distance);
        To((continues ? _target : current) + distance);
    }

    public void To(double offset)
    {
        if (!IsSmooth)
        {
            _isGliding = false;
            viewer.Offset = viewer.Offset.WithY(ClampOffset(offset));
            return;
        }

        if (!_isGliding)
        {
            _isGliding = true;
            _lastFrameTime = null;
            _lastOffset = viewer.Offset.Y;
        }

        _target = ClampOffset(offset);
        QueueFrame();
    }

    public void Stop() => _isGliding = false;

    internal static double Step(double offset, double target, double seconds)
    {
        var next = target + (offset - target) * Math.Exp(-Rate * seconds);
        return Math.Abs(target - next) < 0.5 ? target : next;
    }

    private double ClampOffset(double offset) => Math.Clamp(offset, 0, Math.Max(0, viewer.Extent.Height - viewer.Viewport.Height));

    private void QueueFrame()
    {
        if (!_isFrameQueued && TopLevel.GetTopLevel(viewer) is { } topLevel)
        {
            _isFrameQueued = true;
            topLevel.RequestAnimationFrame(OnFrame);
        }
    }

    private void OnFrame(TimeSpan time)
    {
        _isFrameQueued = false;
        // An offset this did not set means the scroll bar, autoscroll or a key took over.
        if (!_isGliding || viewer.Offset.Y != _lastOffset)
        {
            _isGliding = false;
            return;
        }

        var seconds = _lastFrameTime is { } last ? Math.Min((time - last).TotalSeconds, LongestFrameSeconds) : FirstFrameSeconds;
        _lastFrameTime = time;
        // The list can shrink mid-glide.
        _target = ClampOffset(_target);
        viewer.Offset = viewer.Offset.WithY(Step(_lastOffset, _target, seconds));
        _lastOffset = viewer.Offset.Y;
        if (_lastOffset == _target)
        {
            _isGliding = false;
            return;
        }

        QueueFrame();
    }
}
