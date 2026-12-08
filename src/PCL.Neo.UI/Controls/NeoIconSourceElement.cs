using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using PCL.Neo.UI.Media;

namespace PCL.Neo.UI.Controls;

[TemplatePart("PART_IconPresenter", typeof(ContentPresenter))]
public class NeoIconSourceElement : TemplatedControl
{
    public static readonly StyledProperty<IconSource?> IconSourceProperty = AvaloniaProperty.Register<NeoIconSourceElement, IconSource?>(
        nameof(IconSource));

    public IconSource? IconSource
    {
        get => GetValue(IconSourceProperty);
        set => SetValue(IconSourceProperty, value);
    }

    private ContentPresenter? _iconPresenter;
    private Control? _iconElement;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        _iconPresenter = e.NameScope.Find<ContentPresenter>("PART_IconPresenter");
        _iconPresenter!.Content = _iconElement;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property != IconSourceProperty)
            return;

        _iconElement = (change.NewValue as IconSource)?.CreateIconElement();

        _iconPresenter?.SetCurrentValue(ContentPresenter.ContentProperty, _iconElement);
    }
}
