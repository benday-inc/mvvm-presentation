using System.Globalization;

namespace Benday.Presentation.Wpf.ValueConverters;

/// <summary>
/// Formats a value with a composite format string, for example "{0:C}" or "Total: {0}".
/// One-way only.
/// </summary>
public class StringFormatValueConverter : BendayValueConverterBase
{
    public StringFormatValueConverter()
    {
    }

    public StringFormatValueConverter(string formatString)
    {
        FormatString = formatString;
    }

    /// <summary>
    /// The composite format string. Settable from XAML:
    /// &lt;StringFormatValueConverter x:Key="Money" FormatString="{}{0:C}" /&gt;
    /// </summary>
    public string FormatString { get; set; } = "{0}";

    protected override object? ConvertTo(object? value, Type targetType)
    {
        return string.Format(CultureInfo.CurrentUICulture, FormatString, value);
    }

    protected override object? ConvertFrom(object? value, Type targetType)
    {
        throw new NotSupportedException("StringFormatValueConverter is one-way.");
    }
}
