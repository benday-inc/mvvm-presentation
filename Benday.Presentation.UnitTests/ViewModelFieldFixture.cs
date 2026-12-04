namespace Benday.Presentation.UnitTests;

public class ViewModelFieldFixture
{
    private class Person
    {
        public string Name { get; set; } = string.Empty;

        public override string ToString()
        {
            return Name;
        }
    }

    [Fact]
    public void NewField_IsValidVisibleAndEnabledWithNoValidationMessage()
    {
        var sut = new ViewModelField<string>();

        AssertThat.IsTrue(sut.IsValid, "IsValid");
        AssertThat.IsTrue(sut.IsVisible, "IsVisible");
        AssertThat.IsTrue(sut.IsEnabled, "IsEnabled");
        AssertThat.AreEqual(string.Empty, sut.ValidationMessage, "ValidationMessage");
    }

    [Fact]
    public void Constructor_WithInitialValue_SetsValue()
    {
        var sut = new ViewModelField<int>(123);

        AssertThat.AreEqual(123, sut.Value, "Value");
    }

    [Fact]
    public void Value_StringFieldWithNoValue_IsEmptyString()
    {
        var sut = new ViewModelField<string>();

        AssertThat.AreEqual(string.Empty, sut.Value, "An unset string field should read as an empty string.");
    }

    [Fact]
    public void Value_StringFieldSetToNull_IsEmptyString()
    {
        var sut = new ViewModelField<string>("something");

        sut.Value = null!;

        AssertThat.AreEqual(string.Empty, sut.Value, "A string field set to null should read as an empty string.");
    }

    [Fact]
    public void Value_ValueTypeFieldWithNoValue_IsDefault()
    {
        AssertThat.AreEqual(0, new ViewModelField<int>().Value, "int");
        AssertThat.AreEqual(default(DateTime), new ViewModelField<DateTime>().Value, "DateTime");
        AssertThat.IsFalse(new ViewModelField<bool>().Value, "bool");
    }

    [Fact]
    public void Value_ReferenceTypeFieldWithNoValue_IsNullAndDoesNotThrow()
    {
        var sut = new ViewModelField<Person>();

        AssertThat.IsNull(sut.Value, "An unset reference type field should read as null.");
    }

    [Fact]
    public void Value_NullableValueTypeFieldWithNoValue_IsNull()
    {
        var sut = new ViewModelField<int?>();

        AssertThat.IsFalse(sut.Value.HasValue, "An unset nullable field should have no value.");
    }

    [Fact]
    public void Value_WhenChanged_RaisesPropertyChangedAndOnValueChanged()
    {
        var sut = new ViewModelField<string>("before");
        var tester = new NotifyPropertyChangedTester(sut);
        var onValueChangedCount = 0;
        sut.OnValueChanged += (sender, e) => onValueChangedCount++;

        sut.Value = "after";

        tester.AssertChangeCount(nameof(sut.Value), 1);
        AssertThat.AreEqual(1, onValueChangedCount, "OnValueChanged should be raised once.");
        AssertThat.AreEqual("after", sut.Value, "Value");
    }

    [Fact]
    public void Value_WhenSetToTheSameValue_RaisesNothing()
    {
        var sut = new ViewModelField<int>(42);
        var tester = new NotifyPropertyChangedTester(sut);
        var onValueChangedCount = 0;
        sut.OnValueChanged += (sender, e) => onValueChangedCount++;

        sut.Value = 42;

        tester.AssertNoChange(nameof(sut.Value));
        AssertThat.AreEqual(0, onValueChangedCount, "OnValueChanged should not be raised.");
    }

    [Fact]
    public void IsVisible_WhenSet_RaisesPropertyChanged()
    {
        var sut = new ViewModelField<string>();
        var tester = new NotifyPropertyChangedTester(sut);

        sut.IsVisible = false;

        tester.AssertChange(nameof(sut.IsVisible));
        AssertThat.IsFalse(sut.IsVisible, "IsVisible");
    }

    [Fact]
    public void IsEnabled_WhenSet_RaisesPropertyChanged()
    {
        var sut = new ViewModelField<string>();
        var tester = new NotifyPropertyChangedTester(sut);

        sut.IsEnabled = false;

        tester.AssertChange(nameof(sut.IsEnabled));
        AssertThat.IsFalse(sut.IsEnabled, "IsEnabled");
    }

    [Fact]
    public void IsValidAndValidationMessage_WhenSet_RaisePropertyChanged()
    {
        var sut = new ViewModelField<string>();
        var tester = new NotifyPropertyChangedTester(sut);

        sut.IsValid = false;
        sut.ValidationMessage = "Required";

        tester.AssertChange(0, nameof(sut.IsValid));
        tester.AssertChange(1, nameof(sut.ValidationMessage));
        AssertThat.AreEqual("Required", sut.ValidationMessage, "ValidationMessage");
    }

    [Fact]
    public void ToString_ReturnsTheValueAsAString()
    {
        AssertThat.AreEqual("123", new ViewModelField<int>(123).ToString(), "int");
        AssertThat.AreEqual("hello", new ViewModelField<string>("hello").ToString(), "string");
        AssertThat.AreEqual("Ada", new ViewModelField<Person>(new Person { Name = "Ada" }).ToString(), "object");
    }

    [Fact]
    public void ToString_WhenThereIsNoValue_IsEmptyString()
    {
        AssertThat.AreEqual(string.Empty, new ViewModelField<string>().ToString(), "string");
        AssertThat.AreEqual(string.Empty, new ViewModelField<Person>().ToString(), "reference type");
    }
}
