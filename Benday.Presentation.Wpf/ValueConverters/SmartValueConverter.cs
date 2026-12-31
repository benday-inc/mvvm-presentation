using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Benday.Presentation.Wpf.ValueConverters;
/// <summary>
/// A value converter that converts between the value returned from the user interface and the value used by the view model.
/// The field controls no longer use it: since 4.1 they bind to ViewModelField.Text, which
/// reports text that does not parse. This converter turns such text into 0 or 1900-01-01
/// without saying so; it stays for applications that use it in their own XAML.
/// </summary>
public class SmartValueConverter : BendayValueConverterBase
{
    /// <summary>
    /// If true, then a value of 0 will be converted to an empty string. If false, then 0 will be converted to "0".
    /// </summary>
    public bool ZeroIsEmptyString
    {
        get;
        set;
    }

    private object ConvertForInt32(int value)
    {
        if (ZeroIsEmptyString == true && value == 0)
        {
            return String.Empty;
        }
        else
        {
            return value.ToString();
        }
    }

    private object ConvertForDateTime(DateTime value)
    {
        if (value == default(DateTime))
        {
            return String.Empty;
        }
        else
        {
            return value.ToString(DateTimeFormatInfo.CurrentInfo.ShortDatePattern);
        }
    }

    private object ConvertBackForInt32(object? value)
    {
        try
        {
            if (value is null)
            {
                return 0;
            }
            else
            {
                var valueAsString = value.ToString();

                if (String.IsNullOrEmpty(valueAsString) == true)
                {
                    return 0;
                }
                else
                {
                    return int.Parse(valueAsString);
                }
            }
        }
        catch (Exception)
        {
            return 0;
        }
    }

    private object ConvertBackForDateTime(object? value)
    {
        try
        {
            if (value == null)
            {
                return new DateTime(1900, 1, 1);
            }
            else
            {
                var valueAsString = value.ToString();

                if (String.IsNullOrEmpty(valueAsString) == true)
                {
                    return new DateTime(1900, 1, 1);
                }
                else
                {
                    return DateTime.Parse(valueAsString);
                }
            }
        }
        catch (Exception)
        {
            return new DateTime(1900, 1, 1);
        }
    }

    protected override object? ConvertTo(object? value, Type targetType)
    {
        if (value == null)
        {
            return String.Empty;
        }
        else
        {
            if (value is Int32)
            {
                return ConvertForInt32((int)value);
            }
            else if (value is DateTime)
            {
                return ConvertForDateTime((DateTime)value);
            }
            else
            {
                return value.ToString();
            }
        }
    }

    protected override object? ConvertFrom(object? value, Type targetType)
    {
        if (targetType == typeof(Int32))
        {
            return ConvertBackForInt32(value);
        }
        else if (targetType == typeof(DateTime))
        {
            return ConvertBackForDateTime(value);
        }
        else
        {
            return value;
        }
    }
}
