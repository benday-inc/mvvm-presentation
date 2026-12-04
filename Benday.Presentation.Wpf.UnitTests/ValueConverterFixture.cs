using System.Globalization;
using System.Windows;
using System.Windows.Data;
using Benday.Presentation.Wpf.ValueConverters;

namespace Benday.Presentation.Wpf.UnitTests;

public class ValueConverterFixture
{
    private static object? Convert(IValueConverter converter, object? value, Type? targetType = null)
    {
        return converter.Convert(value, targetType ?? typeof(object), null, CultureInfo.InvariantCulture);
    }

    private static object? ConvertBack(IValueConverter converter, object? value, Type targetType)
    {
        return converter.ConvertBack(value, targetType, null, CultureInfo.InvariantCulture);
    }

    [Theory]
    [InlineData(true, Visibility.Visible)]
    [InlineData(false, Visibility.Collapsed)]
    [InlineData(null, Visibility.Collapsed)]
    [InlineData("true", Visibility.Visible)]
    [InlineData("not a boolean", Visibility.Collapsed)]
    public void Visibility_Convert(object? value, Visibility expected)
    {
        AssertThat.AreEqual<object?>(expected, Convert(new VisibilityValueConverter(), value), $"Value '{value}'");
    }

    [Fact]
    public void Visibility_ConvertBack()
    {
        var sut = new VisibilityValueConverter();

        AssertThat.AreEqual<object?>(true, ConvertBack(sut, Visibility.Visible, typeof(bool)), "Visible");
        AssertThat.AreEqual<object?>(false, ConvertBack(sut, Visibility.Collapsed, typeof(bool)), "Collapsed");
        AssertThat.AreEqual<object?>(false, ConvertBack(sut, Visibility.Hidden, typeof(bool)), "Hidden");
    }

    [Theory]
    [InlineData(true, Visibility.Collapsed)]
    [InlineData(false, Visibility.Visible)]
    [InlineData(null, Visibility.Visible)]
    public void NotVisibility_Convert(object? value, Visibility expected)
    {
        AssertThat.AreEqual<object?>(expected, Convert(new NotVisibilityValueConverter(), value), $"Value '{value}'");
    }

    [Fact]
    public void NotVisibility_ConvertBack()
    {
        var sut = new NotVisibilityValueConverter();

        AssertThat.AreEqual<object?>(false, ConvertBack(sut, Visibility.Visible, typeof(bool)), "Visible");
        AssertThat.AreEqual<object?>(true, ConvertBack(sut, Visibility.Collapsed, typeof(bool)), "Collapsed");
    }

    [Fact]
    public void VisibleIfNull_Convert()
    {
        var sut = new VisibleIfNullValueConverter();

        AssertThat.AreEqual<object?>(Visibility.Visible, Convert(sut, null), "null");
        AssertThat.AreEqual<object?>(Visibility.Collapsed, Convert(sut, "something"), "not null");
    }

    [Fact]
    public void VisibleIfNotNull_Convert()
    {
        var sut = new VisibleIfNotNullValueConverter();

        AssertThat.AreEqual<object?>(Visibility.Collapsed, Convert(sut, null), "null");
        AssertThat.AreEqual<object?>(Visibility.Visible, Convert(sut, "something"), "not null");
    }

    [Fact]
    public void Smart_Convert_Int32()
    {
        AssertThat.AreEqual<object?>("123", Convert(new SmartValueConverter(), 123), "123");
        AssertThat.AreEqual<object?>("0", Convert(new SmartValueConverter(), 0), "zero");
        AssertThat.AreEqual<object?>(string.Empty,
            Convert(new SmartValueConverter { ZeroIsEmptyString = true }, 0), "zero with ZeroIsEmptyString");
    }

    [Fact]
    public void Smart_Convert_NullAndDefaultDate_AreEmptyStrings()
    {
        var sut = new SmartValueConverter();

        AssertThat.AreEqual<object?>(string.Empty, Convert(sut, null), "null");
        AssertThat.AreEqual<object?>(string.Empty, Convert(sut, default(DateTime)), "default date");
    }

    [Theory]
    [InlineData("42", 42)]
    [InlineData("", 0)]
    [InlineData("not a number", 0)]
    [InlineData(null, 0)]
    public void Smart_ConvertBack_Int32(string? text, int expected)
    {
        AssertThat.AreEqual<object?>(expected, ConvertBack(new SmartValueConverter(), text, typeof(int)), $"Text '{text}'");
    }

    [Fact]
    public void Smart_ConvertBack_String_IsUnchanged()
    {
        AssertThat.AreEqual<object?>("hello", ConvertBack(new SmartValueConverter(), "hello", typeof(string)), "string");
    }

    [Fact]
    public void Smart_ConvertBack_DateTime_UnparseableBecomes1900()
    {
        var actual = ConvertBack(new SmartValueConverter(), "not a date", typeof(DateTime));

        AssertThat.AreEqual<object?>(new DateTime(1900, 1, 1), actual, "Unparseable date");
    }

    [Theory]
    [InlineData("42", 42)]
    [InlineData("", 0)]
    [InlineData("4x", 0)]
    public void StringOrInt32_ConvertBack(string text, int expected)
    {
        AssertThat.AreEqual<object?>(expected,
            ConvertBack(new StringOrInt32ValueConverter(), text, typeof(int)), $"Text '{text}'");
    }

    [Fact]
    public void ToUpperCase_Convert()
    {
        var sut = new ToUpperCaseValueConverter();

        AssertThat.AreEqual<object?>("HELLO", Convert(sut, "hello"), "text");
        AssertThat.AreEqual<object?>(string.Empty, Convert(sut, null), "null");
    }

    [Fact]
    public void ShortDate_Convert()
    {
        var sut = new ShortDateValueConverter();
        var date = new DateTime(2026, 12, 4, 13, 30, 0);

        AssertThat.AreEqual<object?>(date.ToString(DateTimeFormatInfo.CurrentInfo.ShortDatePattern),
            Convert(sut, date), "date");
        AssertThat.AreEqual<object?>(string.Empty, Convert(sut, "not a date"), "not a date");
    }

    [Fact]
    public void StringFormat_Convert_UsesTheFormatString()
    {
        AssertThat.AreEqual<object?>("Total: 5", Convert(new StringFormatValueConverter("Total: {0}"), 5), "constructor");
        AssertThat.AreEqual<object?>("[x]",
            Convert(new StringFormatValueConverter { FormatString = "[{0}]" }, "x"), "property");
    }
}
