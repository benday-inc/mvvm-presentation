using System.Windows;

namespace Benday.Presentation.Wpf.ValueConverters;

/// <summary>
/// Converts a boolean to a Visibility: true is Visible, false (or null) is Collapsed.
/// </summary>
public class VisibilityValueConverter : BendayValueConverterBase
{
    protected override object? ConvertTo(object? value, Type targetType)
    {
        return ToBoolean(value) ? Visibility.Visible : Visibility.Collapsed;
    }

    protected override object? ConvertFrom(object? value, Type targetType)
    {
        return value is Visibility visibility ? visibility == Visibility.Visible : true;
    }
}
