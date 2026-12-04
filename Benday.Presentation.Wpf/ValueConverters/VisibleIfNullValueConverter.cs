using System.Windows;

namespace Benday.Presentation.Wpf.ValueConverters;

/// <summary>
/// Visible when the value is null, Collapsed when it is not.
/// Useful for "nothing selected" placeholders.
/// </summary>
public class VisibleIfNullValueConverter : BendayValueConverterBase
{
    protected override object? ConvertTo(object? value, Type targetType)
    {
        return value == null ? Visibility.Visible : Visibility.Collapsed;
    }

    protected override object? ConvertFrom(object? value, Type targetType)
    {
        return DependencyProperty.UnsetValue;
    }
}
