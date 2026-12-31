namespace Benday.Presentation.UnitTests;

public class ViewModelFieldTextFixture
{
    private class Person
    {
        public string Name { get; set; } = string.Empty;

        public override string ToString()
        {
            return Name;
        }
    }

    private readonly record struct Phone(string Digits) : IParsable<Phone>
    {
        public static Phone Parse(string s, IFormatProvider? provider)
        {
            return TryParse(s, provider, out var result) ? result : throw new FormatException();
        }

        public static bool TryParse(string? s, IFormatProvider? provider, out Phone result)
        {
            var digits = new string((s ?? string.Empty).Where(char.IsDigit).ToArray());

            result = new Phone(digits);

            return digits.Length == 10;
        }

        public override string ToString()
        {
            return Digits;
        }
    }

    private class UpperCaseConverter : IFieldTextConverter<string>
    {
        public string InputErrorMessage => "No digits.";

        public string ToText(string value)
        {
            return (value ?? string.Empty).ToUpperInvariant();
        }

        public bool TryParse(string text, out string value)
        {
            value = text.ToLowerInvariant();

            return text.Any(char.IsDigit) == false;
        }
    }

    [Fact]
    public void Text_IntField_IsTheValueAsText()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<int>(123);

        AssertThat.AreEqual("123", sut.Text, "Text");
        AssertThat.IsFalse(sut.HasInputError, "HasInputError");
    }

    [Fact]
    public void Text_StringField_IsTheValue()
    {
        var sut = new ViewModelField<string>("hello");

        AssertThat.AreEqual("hello", sut.Text, "Text");

        sut.Text = "goodbye";

        AssertThat.AreEqual("goodbye", sut.Value, "Value should follow Text.");
        AssertThat.IsTrue(sut.IsValid, "A string field takes any text.");
    }

    [Fact]
    public void Text_StringFieldWithNoValue_IsEmpty()
    {
        var sut = new ViewModelField<string>();

        AssertThat.AreEqual(string.Empty, sut.Text, "Text");
    }

    [Fact]
    public void Text_WhenSetToTextThatParses_SetsValue()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<int>(1);
        var tester = new NotifyPropertyChangedTester(sut);
        var onValueChangedCount = 0;
        sut.OnValueChanged += (sender, e) => onValueChangedCount++;

        sut.Text = "456";

        AssertThat.AreEqual(456, sut.Value, "Value");
        AssertThat.IsFalse(sut.HasInputError, "HasInputError");
        AssertThat.IsTrue(sut.IsValid, "IsValid");
        tester.AssertChangeCount(nameof(sut.Text), 1);
        tester.AssertChangeCount(nameof(sut.Value), 1);
        AssertThat.AreEqual(1, onValueChangedCount, "OnValueChanged should be raised once.");
    }

    [Fact]
    public void Text_WhenSetToTextThatParses_IsNotRewritten()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<double>(0);

        sut.Text = "1.";

        AssertThat.AreEqual(1d, sut.Value, "Value");
        AssertThat.AreEqual("1.", sut.Text, "The text should stay as it was typed.");

        sut.Text = "1.50";

        AssertThat.AreEqual(1.5d, sut.Value, "Value");
        AssertThat.AreEqual("1.50", sut.Text, "The text should stay as it was typed.");
    }

    [Fact]
    public void Text_WhenSetToTextThatDoesNotParse_KeepsTheLastGoodValueAndReportsAnInputError()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<int>(7);
        var tester = new NotifyPropertyChangedTester(sut);

        sut.Text = "7abc";

        AssertThat.AreEqual(7, sut.Value, "Value should stay at the last good value.");
        AssertThat.AreEqual("7abc", sut.Text, "The text should stay as it was typed.");
        AssertThat.IsTrue(sut.HasInputError, "HasInputError");
        AssertThat.IsFalse(sut.IsValid, "IsValid");
        AssertThat.AreEqual("Enter a whole number.", sut.ValidationMessage, "ValidationMessage");
        tester.AssertNoChange(nameof(sut.Value));
        tester.AssertChange(nameof(sut.IsValid));
        tester.AssertChange(nameof(sut.ValidationMessage));
        tester.AssertChange(nameof(sut.HasInputError));
    }

    [Fact]
    public void Text_WhenBadTextIsFollowedByGoodText_ClearsTheInputError()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<int>(7);

        sut.Text = "abc";
        sut.Text = "8";

        AssertThat.AreEqual(8, sut.Value, "Value");
        AssertThat.IsFalse(sut.HasInputError, "HasInputError");
        AssertThat.IsTrue(sut.IsValid, "IsValid");
    }

    [Fact]
    public void Text_WhenBadTextIsFollowedByTextForTheSameValue_ClearsTheInputError()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<int>(7);
        sut.Text = "7x";
        var tester = new NotifyPropertyChangedTester(sut);

        sut.Text = "7";

        AssertThat.IsFalse(sut.HasInputError, "HasInputError");
        AssertThat.IsTrue(sut.IsValid, "IsValid");
        tester.AssertNoChange(nameof(sut.Value));
        tester.AssertChange(nameof(sut.IsValid));
    }

    [Fact]
    public void Text_WhenSetToTheSameText_RaisesNothing()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<int>(42);
        var tester = new NotifyPropertyChangedTester(sut);

        sut.Text = "42";

        AssertThat.AreEqual(0, tester.Changes.Count, "Nothing should have been raised.");
    }

    [Fact]
    public void Text_EmptyTextInAnIntField_IsAnInputError()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<int>(7);

        sut.Text = string.Empty;

        AssertThat.IsTrue(sut.HasInputError, "Empty text is not a whole number.");
        AssertThat.AreEqual(7, sut.Value, "Value");
    }

    [Fact]
    public void Text_NullIsTreatedAsEmptyText()
    {
        var sut = new ViewModelField<string>("hello");

        sut.Text = null!;

        AssertThat.AreEqual(string.Empty, sut.Text, "Text");
        AssertThat.AreEqual(string.Empty, sut.Value, "Value");
    }

    [Fact]
    public void Value_WhenSetFromCode_RewritesTextAndClearsTheInputError()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<int>(7);
        sut.Text = "7abc";
        var tester = new NotifyPropertyChangedTester(sut);

        sut.Value = 42;

        AssertThat.AreEqual("42", sut.Text, "Text");
        AssertThat.IsFalse(sut.HasInputError, "HasInputError");
        AssertThat.IsTrue(sut.IsValid, "IsValid");
        tester.AssertChange(nameof(sut.Text));
        tester.AssertChange(nameof(sut.Value));
        tester.AssertChange(nameof(sut.IsValid));
    }

    [Fact]
    public void Value_WhenSetToTheSameValueWhileThereIsAnInputError_RewritesTextAndClearsTheInputError()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<int>(7);
        sut.Text = "7abc";
        var tester = new NotifyPropertyChangedTester(sut);

        sut.Value = 7;

        AssertThat.AreEqual("7", sut.Text, "Text");
        AssertThat.IsFalse(sut.HasInputError, "HasInputError");
        tester.AssertNoChange(nameof(sut.Value));
        tester.AssertChange(nameof(sut.Text));
    }

    [Fact]
    public void Text_NullableIntField_EmptyTextIsNull()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<int?>(5);

        AssertThat.AreEqual("5", sut.Text, "Text");

        sut.Text = string.Empty;

        AssertThat.IsFalse(sut.Value.HasValue, "Empty text should be null.");
        AssertThat.IsFalse(sut.HasInputError, "HasInputError");

        sut.Text = "12";

        AssertThat.AreEqual(12, sut.Value, "Value");

        sut.Text = "twelve";

        AssertThat.IsTrue(sut.HasInputError, "HasInputError");
        AssertThat.AreEqual(12, sut.Value, "Value should stay at the last good value.");
    }

    [Fact]
    public void Text_NullableFieldWithNoValue_IsEmpty()
    {
        var sut = new ViewModelField<int?>();

        AssertThat.AreEqual(string.Empty, sut.Text, "Text");
    }

    [Fact]
    public void Text_UsesTheCurrentCulture()
    {
        using var culture = new CultureScope("de-DE");
        var sut = new ViewModelField<decimal>(1.5m);

        AssertThat.AreEqual("1,5", sut.Text, "Text should be formatted for the culture.");

        sut.Text = "2,25";

        AssertThat.AreEqual(2.25m, sut.Value, "Text should be parsed for the culture.");
    }

    [Fact]
    public void Text_DateTimeField_IsAShortDateAndEmptyForTheDefaultValue()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<DateTime>();

        AssertThat.AreEqual(string.Empty, sut.Text, "A date that was never set should show as empty.");

        sut.Text = "12/31/2026";

        AssertThat.AreEqual(new DateTime(2026, 12, 31), sut.Value, "Value");

        sut.Value = new DateTime(2027, 1, 2);

        AssertThat.AreEqual("1/2/2027", sut.Text, "Text");

        sut.Text = "not a date";

        AssertThat.IsTrue(sut.HasInputError, "HasInputError");
        AssertThat.AreEqual("Enter a date.", sut.ValidationMessage, "ValidationMessage");
        AssertThat.AreEqual(new DateTime(2027, 1, 2), sut.Value, "Value should stay at the last good value.");

        sut.Text = string.Empty;

        AssertThat.IsFalse(sut.HasInputError, "An empty date box is no date, not an error.");
        AssertThat.AreEqual(default(DateTime), sut.Value, "Value");
    }

    [Fact]
    public void Text_OtherBuiltInTypes_ParseAndReportTheirOwnMessage()
    {
        using var culture = new CultureScope();

        var number = new ViewModelField<double>(0);
        number.Text = "2.5";
        AssertThat.AreEqual(2.5d, number.Value, "double");
        number.Text = "x";
        AssertThat.AreEqual("Enter a number.", number.ValidationMessage, "double message");

        var date = new ViewModelField<DateOnly>();
        date.Text = "3/4/2027";
        AssertThat.AreEqual(new DateOnly(2027, 3, 4), date.Value, "DateOnly");

        var time = new ViewModelField<TimeOnly>();
        time.Text = "1:30 PM";
        AssertThat.AreEqual(new TimeOnly(13, 30), time.Value, "TimeOnly");
        time.Text = "x";
        AssertThat.AreEqual("Enter a time.", time.ValidationMessage, "TimeOnly message");

        var id = new ViewModelField<Guid>();
        var expected = Guid.NewGuid();
        id.Text = expected.ToString();
        AssertThat.AreEqual(expected, id.Value, "Guid");

        var flag = new ViewModelField<bool>();
        flag.Text = "true";
        AssertThat.IsTrue(flag.Value, "bool");
    }

    [Fact]
    public void Text_TypeThatImplementsIParsable_GetsAConverterOnItsOwn()
    {
        var sut = new ViewModelField<Phone>();

        sut.Text = "(555) 123-4567";

        AssertThat.AreEqual(new Phone("5551234567"), sut.Value, "Value");
        AssertThat.IsFalse(sut.HasInputError, "HasInputError");

        sut.Text = "555";

        AssertThat.IsTrue(sut.HasInputError, "HasInputError");
        AssertThat.AreEqual(new Phone("5551234567"), sut.Value, "Value should stay at the last good value.");
    }

    [Fact]
    public void Text_TypeWithNoTextForm_ShowsToStringAndRejectsTypedText()
    {
        var sut = new ViewModelField<Person>(new Person { Name = "Ada" });

        AssertThat.AreEqual("Ada", sut.Text, "Text");

        sut.Text = "Grace";

        AssertThat.IsTrue(sut.HasInputError, "HasInputError");
        AssertThat.AreEqual("Ada", sut.Value.Name, "Value");
    }

    [Fact]
    public void TextConverter_WhenSet_IsUsedForTextAndParsing()
    {
        var sut = new ViewModelField<string>("abc");
        var tester = new NotifyPropertyChangedTester(sut);

        sut.TextConverter = new UpperCaseConverter();

        AssertThat.AreEqual("ABC", sut.Text, "Text should be rewritten by the new converter.");
        tester.AssertChange(nameof(sut.Text));

        sut.Text = "XYZ";

        AssertThat.AreEqual("xyz", sut.Value, "Value");

        sut.Text = "X1";

        AssertThat.IsTrue(sut.HasInputError, "HasInputError");
        AssertThat.AreEqual("No digits.", sut.ValidationMessage, "The converter's message should be used.");
    }

    [Fact]
    public void TextConverter_Null_Throws()
    {
        var sut = new ViewModelField<string>();

        Assert.Throws<ArgumentNullException>(() => sut.TextConverter = null!);
    }

    [Fact]
    public void ParsableTextConverter_Format_IsUsedForText()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<decimal>(1234.5m)
        {
            TextConverter = new ParsableTextConverter<decimal>("Enter an amount.", "N2")
        };

        AssertThat.AreEqual("1,234.50", sut.Text, "Text");

        sut.Text = "2,000.75";

        AssertThat.AreEqual(2000.75m, sut.Value, "Value");
    }

    [Fact]
    public void InputErrorMessage_WhenSet_ReplacesTheConvertersMessage()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<int>(1);

        AssertThat.AreEqual("Enter a whole number.", sut.InputErrorMessage, "The default message");

        sut.InputErrorMessage = "Numbers only, please.";
        sut.Text = "x";

        AssertThat.AreEqual("Numbers only, please.", sut.ValidationMessage, "ValidationMessage");
    }

    [Fact]
    public void InputErrorMessage_WhenSetWhileThereIsAnInputError_UpdatesValidationMessage()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<int>(1);
        sut.Text = "x";
        var tester = new NotifyPropertyChangedTester(sut);

        sut.InputErrorMessage = "Numbers only, please.";

        AssertThat.AreEqual("Numbers only, please.", sut.ValidationMessage, "ValidationMessage");
        tester.AssertChange(nameof(sut.ValidationMessage));
    }
}
