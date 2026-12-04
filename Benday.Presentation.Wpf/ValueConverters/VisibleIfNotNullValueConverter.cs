using System.Windows;

namespace Benday.Presentation.Wpf.ValueConverters;

/// <summary>
/// Visible when the value is not null, Collapsed when it is.
/// Useful for a detail panel that should only show when something is selected.
/// </summary>
public class VisibleIfNotNullValueConverter : BendayValueConverterBase
{
    protected override object? ConvertTo(object? value, Type targetType)
    {
        return value == null ? Visibility.Collapsed : Visibility.Visible;
    }

    protected override object? ConvertFrom(object? value, Type targetType)
    {
        return DependencyProperty.UnsetValue;
    }
}
