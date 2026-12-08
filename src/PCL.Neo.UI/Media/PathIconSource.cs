using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace PCL.Neo.UI.Media;

public class PathIconSource : IconSource
{
    public static readonly StyledProperty<Geometry?> DataProperty = AvaloniaProperty.Register<PathIconSource, Geometry?>(
            nameof(Data));

    public Geometry? Data
    {
        get => GetValue(DataProperty);
        set => SetValue(DataProperty, value);
    }

    protected override Control CreateIconElementCore()
    {
        return new PathIcon
        {
            Data = Data,
            Width = double.NaN,
            Height = double.NaN,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch
        };
    }

    protected override AvaloniaProperty? GetIconElementPropertyCore(AvaloniaProperty sourceProperty)
    {
        if (sourceProperty == DataProperty)
            return PathIcon.DataProperty;

        return base.GetIconElementPropertyCore(sourceProperty);
    }
}