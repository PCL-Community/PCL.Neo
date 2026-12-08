using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace PCL.Neo.UI.Media;

public abstract class IconSource : AvaloniaObject
{
    public static readonly StyledProperty<IBrush?> ForegroundProperty = AvaloniaProperty.Register<IconSource, IBrush?>(
        nameof(Foreground));

    public IBrush? Foreground
    {
        get => GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }
    
    private readonly List<WeakReference<Control>> _createdIconElements = [];
    
    public Control CreateIconElement()
    {
        var element = CreateIconElementCore();
        
        if (IsSet(ForegroundProperty))
        {
            element.SetValue(TemplatedControl.ForegroundProperty, Foreground);
        }
        
        _createdIconElements.Add(new WeakReference<Control>(element));

        return element;
    }

    protected abstract Control CreateIconElementCore();
    
    protected virtual AvaloniaProperty? GetIconElementPropertyCore(AvaloniaProperty sourceProperty)
    {
        return sourceProperty == ForegroundProperty ? TemplatedControl.ForegroundProperty : null;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        var targetProperty = GetIconElementPropertyCore(change.Property);

        if (targetProperty is null)
            return;

        for (var i = _createdIconElements.Count - 1; i >= 0; i--)
        {
            var weakReference = _createdIconElements[i];

            if (!weakReference.TryGetTarget(out var element))
            {
                _createdIconElements.RemoveAt(i);
                continue;
            }

            if (IsSet(change.Property))
            {
                element.SetValue(targetProperty, change.NewValue);
            }
            else
            {
                element.ClearValue(targetProperty);
            }
        }
    }
}
