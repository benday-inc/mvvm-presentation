using System;
using System.Linq;

namespace Benday.Presentation.ValueConverters;

/// <summary>
/// Value converter that returns true (visible) when the bound value is not null,
/// and false (hidden) when the value is null. Useful for showing UI elements
/// only when data is present.
/// </summary>
public class VisibleIfNotNullValueConverter : BendayValueConverterBase
{
    /// <summary>
    /// Converts a value to a boolean indicating visibility.
    /// </summary>
    /// <param name="value">The value to check for null.</param>
    /// <param name="targetType">The target type (typically bool).</param>
    /// <returns>True if value is not null, false otherwise.</returns>
    protected override object? ConvertTo(object? value, Type targetType)
    {
        if (value == null)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    /// <summary>
    /// Converts back from boolean to the original value. This converter does not support two-way binding.
    /// </summary>
    /// <param name="value">The boolean value.</param>
    /// <param name="targetType">The target type.</param>
    /// <returns>Always returns true.</returns>
    protected override object? ConvertFrom(object? value, Type targetType)
    {
        return true;
    }
}
