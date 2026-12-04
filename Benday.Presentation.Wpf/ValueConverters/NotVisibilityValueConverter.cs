using System.Windows;

namespace Benday.Presentation.Wpf.ValueConverters;

/// <summary>
/// Converts a boolean to the opposite Visibility: false is Visible, true is Collapsed.
/// The field controls use it to show a validation message when IsValid is false.
/// A null value is Visible.
/// </summary>
public class NotVisibilityValueConverter : BendayValueConverterBase
{
    protected override object? ConvertTo(object? value, Type targetType)
    {
        if (value == null)
        {
            return Visibility.Visible;
        }

        return ToBoolean(value) ? Visibility.Collapsed : Visibility.Visible;
    }

    protected override object? ConvertFrom(object? value, Type targetType)
    {
        return value is Visibility visibility ? visibility != Visibility.Visible : false;
    }
}
