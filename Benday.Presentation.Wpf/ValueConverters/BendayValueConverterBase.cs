using System.Globalization;
using System.Windows.Data;

namespace Benday.Presentation.Wpf.ValueConverters;

/// <summary>
/// Base class for value converters that provides an implementation of WPF's IValueConverter.
/// </summary>
public abstract class BendayValueConverterBase : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return ConvertTo(value, targetType);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return ConvertFrom(value, targetType);
    }

    /// <summary>
    /// Converts a view model value to the value the control shows.
    /// </summary>
    protected abstract object? ConvertTo(object? value, Type targetType);

    /// <summary>
    /// Converts the control's value back to the view model's type.
    /// </summary>
    protected abstract object? ConvertFrom(object? value, Type targetType);

    /// <summary>
    /// Reads a value as a boolean: a bool is used as is, anything else is parsed
    /// from its string form, and null or unparseable values are false.
    /// </summary>
    protected static bool ToBoolean(object? value)
    {
        if (value is bool valueAsBoolean)
        {
            return valueAsBoolean;
        }
        else if (value != null && bool.TryParse(value.ToString(), out var parsed) == true)
        {
            return parsed;
        }
        else
        {
            return false;
        }
    }
}
