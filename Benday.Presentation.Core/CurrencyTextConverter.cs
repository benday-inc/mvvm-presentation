using System.Globalization;

namespace Benday.Presentation;

/// <summary>
/// The text converter for an amount of money in a decimal field. It shows the value with
/// the culture's currency symbol and number of decimal places ("$1,234.50"), reads text
/// with or without the symbol, and treats text with too many decimal places as not valid.
/// </summary>
public class CurrencyTextConverter : IFieldTextConverter<decimal>
{
    /// <summary>
    /// When true (the default) the text has the currency symbol: "$19.99". When false it
    /// is the number alone: "19.99". Typed text may have the symbol either way.
    /// </summary>
    public bool ShowCurrencySymbol { get; set; } = true;

    /// <summary>
    /// The number of decimal places to show and the most that typed text may have. Null
    /// (the default) uses the culture's number for its currency: 2 for US dollars, 0 for yen.
    /// </summary>
    public int? DecimalPlaces { get; set; }

    /// <summary>
    /// The culture whose currency this is. Null (the default) uses the current culture.
    /// </summary>
    public CultureInfo? Culture { get; set; }

    private string? _InputErrorMessage;

    /// <inheritdoc />
    public string InputErrorMessage
    {
        get
        {
            if (_InputErrorMessage != null)
            {
                return _InputErrorMessage;
            }

            var places = PlacesInUse;

            return places switch
            {
                0 => "Enter an amount with no decimal places.",
                1 => "Enter an amount with no more than 1 decimal place.",
                _ => $"Enter an amount with no more than {places} decimal places."
            };
        }
        set
        {
            _InputErrorMessage = value;
        }
    }

    private CultureInfo CultureInUse
    {
        get
        {
            return Culture ?? CultureInfo.CurrentCulture;
        }
    }

    private int PlacesInUse
    {
        get
        {
            return DecimalPlaces ?? CultureInUse.NumberFormat.CurrencyDecimalDigits;
        }
    }

    /// <inheritdoc />
    public string ToText(decimal value)
    {
        var format = (ShowCurrencySymbol == true ? "C" : "N") + PlacesInUse;

        return value.ToString(format, CultureInUse);
    }

    /// <inheritdoc />
    public bool TryParse(string text, out decimal value)
    {
        if (decimal.TryParse(text, NumberStyles.Currency, CultureInUse, out var parsed) == false)
        {
            value = default;

            return false;
        }

        if (decimal.Round(parsed, PlacesInUse) != parsed)
        {
            // more decimal places than the currency has
            value = default;

            return false;
        }

        value = parsed;

        return true;
    }
}
