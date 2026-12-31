using System.Globalization;

namespace Benday.Presentation.UnitTests;

public class CurrencyTextConverterFixture
{
    private static ViewModelField<decimal> CreateField(decimal value, CurrencyTextConverter converter)
    {
        return new ViewModelField<decimal>(value) { TextConverter = converter };
    }

    [Fact]
    public void ToText_ShowsTheCurrencySymbolAndTwoDecimalPlaces()
    {
        using var culture = new CultureScope();
        var sut = new CurrencyTextConverter();

        AssertThat.AreEqual("$19.99", sut.ToText(19.99m), "19.99");
        AssertThat.AreEqual("$19.50", sut.ToText(19.5m), "19.5");
        AssertThat.AreEqual("$1,234.00", sut.ToText(1234m), "1234");
    }

    [Fact]
    public void ToText_WithoutTheSymbol_IsTheNumberAlone()
    {
        using var culture = new CultureScope();
        var sut = new CurrencyTextConverter { ShowCurrencySymbol = false };

        AssertThat.AreEqual("19.50", sut.ToText(19.5m), "19.5");
        AssertThat.AreEqual("1,234.00", sut.ToText(1234m), "1234");
    }

    [Theory]
    [InlineData("19.99", "19.99")]
    [InlineData("$19.99", "19.99")]
    [InlineData("19.5", "19.5")]
    [InlineData("19", "19")]
    [InlineData("$1,234.50", "1234.5")]
    [InlineData("19.990", "19.99")]
    public void TryParse_AcceptsAmountsWithOrWithoutTheSymbol(string text, string expected)
    {
        using var culture = new CultureScope();
        var sut = new CurrencyTextConverter();

        var actual = sut.TryParse(text, out var value);

        AssertThat.IsTrue(actual, $"'{text}' should parse.");
        AssertThat.AreEqual(decimal.Parse(expected, CultureInfo.InvariantCulture), value, $"Value for '{text}'");
    }

    [Theory]
    [InlineData("19.999")]
    [InlineData("119.991")]
    [InlineData("abc")]
    [InlineData("")]
    public void TryParse_RejectsTooManyDecimalPlacesAndTextThatIsNotAnAmount(string text)
    {
        using var culture = new CultureScope();
        var sut = new CurrencyTextConverter();

        AssertThat.IsFalse(sut.TryParse(text, out _), $"'{text}' should not parse.");
    }

    [Fact]
    public void InputErrorMessage_SaysHowManyDecimalPlaces()
    {
        using var culture = new CultureScope();

        AssertThat.AreEqual("Enter an amount with no more than 2 decimal places.",
            new CurrencyTextConverter().InputErrorMessage, "US dollars");
        AssertThat.AreEqual("Enter an amount with no decimal places.",
            new CurrencyTextConverter { DecimalPlaces = 0 }.InputErrorMessage, "No decimal places");
        AssertThat.AreEqual("Enter an amount with no more than 1 decimal place.",
            new CurrencyTextConverter { DecimalPlaces = 1 }.InputErrorMessage, "One decimal place");
        AssertThat.AreEqual("Mine.",
            new CurrencyTextConverter { InputErrorMessage = "Mine." }.InputErrorMessage, "A message that was set");
    }

    [Fact]
    public void DecimalPlaces_WhenSet_IsUsedForTextAndParsing()
    {
        using var culture = new CultureScope();
        var sut = new CurrencyTextConverter { DecimalPlaces = 3 };

        AssertThat.AreEqual("$1.500", sut.ToText(1.5m), "Text");
        AssertThat.IsTrue(sut.TryParse("1.125", out var value), "Three decimal places should parse.");
        AssertThat.AreEqual(1.125m, value, "Value");
        AssertThat.IsFalse(sut.TryParse("1.1255", out _), "Four decimal places should not parse.");
    }

    [Fact]
    public void Culture_DecidesTheSymbolTheSeparatorsAndTheDecimalPlaces()
    {
        using var culture = new CultureScope();
        var yen = new CurrencyTextConverter { Culture = new CultureInfo("ja-JP") };
        var euro = new CurrencyTextConverter { Culture = new CultureInfo("de-DE"), ShowCurrencySymbol = false };

        AssertThat.IsFalse(yen.TryParse("100.5", out _), "Yen has no decimal places.");
        AssertThat.IsTrue(yen.TryParse("100", out var yenValue), "A whole number of yen should parse.");
        AssertThat.AreEqual(100m, yenValue, "Yen value");

        AssertThat.AreEqual("1.234,50", euro.ToText(1234.5m), "German text");
        AssertThat.IsTrue(euro.TryParse("2,25", out var euroValue), "A German decimal comma should parse.");
        AssertThat.AreEqual(2.25m, euroValue, "Euro value");
    }

    [Fact]
    public void Field_TextWithTooManyDecimalPlaces_IsAnInputError()
    {
        using var culture = new CultureScope();
        var sut = CreateField(19.99m, new CurrencyTextConverter());

        AssertThat.AreEqual("$19.99", sut.Text, "Text");

        sut.Text = "119.991";

        AssertThat.IsTrue(sut.HasInputError, "HasInputError");
        AssertThat.AreEqual(19.99m, sut.Value, "Value should stay at the last good value.");
        AssertThat.AreEqual(
            "Enter an amount with no more than 2 decimal places.", sut.ValidationMessage, "ValidationMessage");
    }

    [Fact]
    public void Field_NullableDecimal_UsesTheCurrencyConverterAndEmptyTextIsNull()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<decimal?>(5m)
        {
            TextConverter = new NullableTextConverter<decimal>(new CurrencyTextConverter())
        };

        AssertThat.AreEqual("$5.00", sut.Text, "Text");

        sut.Text = string.Empty;

        AssertThat.IsFalse(sut.Value.HasValue, "Empty text should be null.");
        AssertThat.IsFalse(sut.HasInputError, "HasInputError");
    }

    [Fact]
    public void FormatText_RewritesTheTextInTheConvertersFormat()
    {
        using var culture = new CultureScope();
        var sut = CreateField(1m, new CurrencyTextConverter());
        sut.Text = "19.5";
        var tester = new NotifyPropertyChangedTester(sut);

        AssertThat.AreEqual("19.5", sut.Text, "The text should stay as typed until FormatText is called.");

        sut.FormatText();

        AssertThat.AreEqual("$19.50", sut.Text, "Text");
        AssertThat.AreEqual(19.5m, sut.Value, "Value");
        tester.AssertChangeCount(nameof(sut.Text), 1);
        tester.AssertNoChange(nameof(sut.Value));
    }

    [Fact]
    public void FormatText_IntField_TidiesTheText()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<int>(1);
        sut.Text = "007";

        sut.FormatText();

        AssertThat.AreEqual("7", sut.Text, "Text");
    }

    [Fact]
    public void FormatText_WhileThereIsAnInputError_LeavesTheTextAlone()
    {
        using var culture = new CultureScope();
        var sut = CreateField(1m, new CurrencyTextConverter());
        sut.Text = "19.999";
        var tester = new NotifyPropertyChangedTester(sut);

        sut.FormatText();

        AssertThat.AreEqual("19.999", sut.Text, "The text should be left for the user to fix.");
        AssertThat.IsTrue(sut.HasInputError, "HasInputError");
        AssertThat.AreEqual(0, tester.Changes.Count, "Nothing should have been raised.");
    }

    [Fact]
    public void FormatText_WhenTheTextIsAlreadyFormatted_RaisesNothing()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<int>(42);
        var tester = new NotifyPropertyChangedTester(sut);

        sut.FormatText();

        AssertThat.AreEqual(0, tester.Changes.Count, "Nothing should have been raised.");
    }

    [Fact]
    public void ITextField_LetsAControlFormatAFieldWithoutKnowingItsType()
    {
        using var culture = new CultureScope();
        ITextField sut = CreateField(1m, new CurrencyTextConverter());

        sut.Text = "2";
        sut.FormatText();

        AssertThat.AreEqual("$2.00", sut.Text, "Text");
    }
}
