using System;
using Avalonia;
using Avalonia.Layout;

namespace ComfyPromptViewer;

// Fixed-size square cells placed purely by index. Replaces UniformGridLayout, whose flow algorithm
// left-aligns a partly realized first row while scrolling, drawing tiles in the wrong column.
// Elements the layout stops requesting are recycled by ItemsRepeater itself.
internal sealed class GalleryGridLayout : VirtualizingLayout
{
    private double _itemExtent = 1;
    private int _columns = 1;
    private int _first;
    private int _last = -1;

    public double ItemExtent
    {
        get => _itemExtent;
        set
        {
            _itemExtent = value;
            InvalidateMeasure();
        }
    }

    protected override Size MeasureOverride(VirtualizingLayoutContext context, Size availableSize)
    {
        var count = context.ItemCount;
        _columns = (int)Math.Max(1, Math.Floor(availableSize.Width / _itemExtent));
        var rows = (count + _columns - 1) / _columns;

        // Clamped as doubles: the realization rect can be empty or unbounded before the first viewport.
        var realization = context.RealizationRect;
        var firstRow = (int)Math.Clamp(Math.Floor(realization.Top / _itemExtent), 0, rows);
        var endRow = (int)Math.Clamp(Math.Ceiling(realization.Bottom / _itemExtent), firstRow, rows);
        _first = firstRow * _columns;
        _last = Math.Min(count, endRow * _columns) - 1;

        var cell = new Size(_itemExtent, _itemExtent);
        for (var index = _first; index <= _last; index++)
        {
            context.GetOrCreateElementAt(index).Measure(cell);
        }

        return new Size(_columns * _itemExtent, rows * _itemExtent);
    }

    protected override Size ArrangeOverride(VirtualizingLayoutContext context, Size finalSize)
    {
        for (var index = _first; index <= _last; index++)
        {
            context.GetOrCreateElementAt(index).Arrange(new Rect(
                index % _columns * _itemExtent,
                index / _columns * _itemExtent,
                _itemExtent,
                _itemExtent));
        }

        return finalSize;
    }
}
