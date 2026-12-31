using System.ComponentModel.DataAnnotations;

namespace Benday.Presentation.UnitTests;

public class ViewModelFieldValidationFixture
{
    private class NoSpacesValidator : IFieldValidator<string>
    {
        public IEnumerable<string> Validate(string value)
        {
            if (value.Contains(' ') == true)
            {
                yield return "{0} cannot contain a space.";
            }

            if (value.Length > 5)
            {
                yield return "{0} is too long.";
            }
        }
    }

    [Fact]
    public void Validate_FieldWithNoValidators_ChangesNothing()
    {
        var sut = new ViewModelField<string>();
        sut.IsValid = false;
        sut.ValidationMessage = "Set by hand.";
        var tester = new NotifyPropertyChangedTester(sut);

        var actual = sut.Validate();

        AssertThat.IsFalse(actual, "Validate should return the current IsValid.");
        AssertThat.AreEqual("Set by hand.", sut.ValidationMessage, "ValidationMessage");
        AssertThat.AreEqual(0, tester.Changes.Count, "Nothing should have been raised.");
    }

    [Fact]
    public void Validate_FieldWithNoValidatorsAndNoMessages_IsTrue()
    {
        var sut = new ViewModelField<string>();

        AssertThat.IsTrue(sut.Validate(), "Validate");
    }

    [Fact]
    public void ValidateWith_DoesNotValidateOnItsOwn()
    {
        var sut = new ViewModelField<string>(string.Empty)
            .ValidateWith(value => value.Length > 0, "Required.");

        AssertThat.IsTrue(sut.IsValid, "A new form should not open with errors.");

        sut.Value = "x";
        sut.Value = string.Empty;

        AssertThat.IsTrue(sut.IsValid, "Nothing should validate until Validate() is called.");
    }

    [Fact]
    public void Validate_WithAFunction_AddsARuleMessageWhenItFails()
    {
        var sut = new ViewModelField<string>(string.Empty)
            .ValidateWith(value => value.Length > 0, "Required.");
        var tester = new NotifyPropertyChangedTester(sut);

        var actual = sut.Validate();

        AssertThat.IsFalse(actual, "Validate");
        AssertThat.IsFalse(sut.IsValid, "IsValid");
        var message = sut.Messages.ShouldHaveSingleElement("There should be one message.");
        AssertThat.AreEqual("Required.", message.Message, "Message");
        AssertThat.AreEqual(FieldMessageSource.Rule, message.Source, "Source");
        tester.AssertChange(nameof(sut.IsValid));
        tester.AssertChange(nameof(sut.ValidationMessage));
    }

    [Fact]
    public void Validate_WhenTheValueIsFixed_RemovesTheRuleMessage()
    {
        var sut = new ViewModelField<string>(string.Empty)
            .ValidateWith(value => value.Length > 0, "Required.");
        sut.Validate();

        sut.Value = "something";

        AssertThat.IsFalse(sut.IsValid, "The message should stay until Validate() is called again.");

        var actual = sut.Validate();

        AssertThat.IsTrue(actual, "Validate");
        sut.Messages.ShouldBeEmpty("The message should be gone.");
    }

    [Fact]
    public void Validate_CalledTwice_DoesNotRepeatTheMessage()
    {
        var sut = new ViewModelField<string>(string.Empty)
            .ValidateWith(value => value.Length > 0, "Required.");

        sut.Validate();
        sut.Validate();

        sut.Messages.ShouldHaveSingleElement("There should be one message.");
    }

    [Fact]
    public void Validate_WithSeveralValidators_RunsAllOfThem()
    {
        var sut = new ViewModelField<string>("a b c d")
            .ValidateWith(value => value.StartsWith('x'), "Must start with x.")
            .ValidateWith(new NoSpacesValidator());

        sut.Validate();

        AssertThat.AreEqual(3, sut.Messages.Count, "Messages count");
        AssertThat.AreEqual(
            string.Join(Environment.NewLine,
                "Must start with x.", "value cannot contain a space.", "value is too long."),
            sut.ValidationMessage,
            "ValidationMessage");
    }

    [Fact]
    public void Validate_DoesNotRemoveAManualMessage()
    {
        var sut = new ViewModelField<string>("ok")
            .ValidateWith(value => value.Length > 0, "Required.");
        sut.AddError("Already taken.");

        var actual = sut.Validate();

        AssertThat.IsFalse(actual, "The manual message should keep the field invalid.");
        sut.Messages.ShouldHaveSingleElement("The manual message should remain.");
    }

    [Fact]
    public void Validate_WhileThereIsAnInputError_RunsNoValidatorAndIsFalse()
    {
        using var culture = new CultureScope();
        var callCount = 0;
        var sut = new ViewModelField<int>(5)
            .ValidateWith(value => { callCount++; return true; }, "Never.");
        sut.Text = "x";

        var actual = sut.Validate();

        AssertThat.IsFalse(actual, "Validate");
        AssertThat.AreEqual(0, callCount, "No validator should run against the last good value.");
    }

    [Fact]
    public void ValidateOnValueChanged_ValidatesWhenTheValueChanges()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<int>(5).ValidateRange(1, 10);
        sut.ValidateOnValueChanged = true;

        sut.Value = 11;

        AssertThat.IsFalse(sut.IsValid, "Setting the value should validate.");

        sut.Text = "3";

        AssertThat.IsTrue(sut.IsValid, "Typing a value should validate.");
    }

    [Fact]
    public void LabelToken_IsReplacedByTheLabelText()
    {
        var sut = new ViewModelField<string>(string.Empty) { LabelText = "First name" }
            .ValidateWith(value => value.Length > 0, "{0} is required.");

        sut.Validate();

        AssertThat.AreEqual("First name is required.", sut.ValidationMessage, "ValidationMessage");
    }

    [Fact]
    public void LabelToken_WithNoLabelText_IsTheWordValue()
    {
        var sut = new ViewModelField<string>(string.Empty)
            .ValidateWith(value => value.Length > 0, "A {0} is required.");

        sut.Validate();

        AssertThat.AreEqual("A value is required.", sut.ValidationMessage, "ValidationMessage");
    }

    [Fact]
    public void LabelToken_UsesTheLabelTextAtTheTimeOfValidation()
    {
        var sut = new ViewModelField<string>(string.Empty)
            .ValidateWith(value => value.Length > 0, "{0} is required.");

        sut.LabelText = "Email";
        sut.Validate();

        AssertThat.AreEqual("Email is required.", sut.ValidationMessage, "ValidationMessage");
    }

    [Fact]
    public void LabelToken_OtherBracesInAFunctionMessageAreLeftAlone()
    {
        var sut = new ViewModelField<string>(string.Empty) { LabelText = "Code" }
            .ValidateWith(value => value.Length > 0, "{0} must look like {AB-12} or {1}.");

        sut.Validate();

        AssertThat.AreEqual("Code must look like {AB-12} or {1}.", sut.ValidationMessage, "ValidationMessage");
    }

    [Fact]
    public void ValidateRange_AcceptsTheEndsAndRejectsOutside()
    {
        var sut = new ViewModelField<int>(1).ValidateRange(1, 10);

        AssertThat.IsTrue(sut.Validate(), "The minimum should be valid.");

        sut.Value = 10;
        AssertThat.IsTrue(sut.Validate(), "The maximum should be valid.");

        sut.Value = 0;
        AssertThat.IsFalse(sut.Validate(), "Below the minimum should be invalid.");
        AssertThat.AreEqual("Enter a value from 1 to 10.", sut.ValidationMessage, "The default message");

        sut.Value = 11;
        AssertThat.IsFalse(sut.Validate(), "Above the maximum should be invalid.");
    }

    [Fact]
    public void ValidateRange_TakesAMessageWithTheLabelToken()
    {
        var sut = new ViewModelField<decimal>(0m) { LabelText = "Price" }
            .ValidateRange(0.01m, 100m, "{0} is out of range.");

        sut.Validate();

        AssertThat.AreEqual("Price is out of range.", sut.ValidationMessage, "ValidationMessage");
    }

    [Fact]
    public void ValidateRange_WorksForDates()
    {
        var sut = new ViewModelField<DateOnly>(new DateOnly(2026, 6, 1))
            .ValidateRange(new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31));

        AssertThat.IsFalse(sut.Validate(), "A date before the range should be invalid.");

        sut.Value = new DateOnly(2027, 6, 1);

        AssertThat.IsTrue(sut.Validate(), "A date in the range should be valid.");
    }

    [Fact]
    public void ValidateWith_RequiredAttribute_UsesTheLabelTextInTheStandardMessage()
    {
        var sut = new ViewModelField<string>(string.Empty) { LabelText = "Email" }
            .ValidateWith(new RequiredAttribute());

        sut.Validate();

        AssertThat.AreEqual("The Email field is required.", sut.ValidationMessage, "ValidationMessage");

        sut.Value = "someone@example.com";

        AssertThat.IsTrue(sut.Validate(), "A value should satisfy the attribute.");
    }

    [Fact]
    public void ValidateWith_Attribute_WithNoLabelTextUsesTheWordValue()
    {
        var sut = new ViewModelField<int>(500).ValidateWith(new RangeAttribute(1, 120));

        sut.Validate();

        AssertThat.AreEqual(
            "The field value must be between 1 and 120.", sut.ValidationMessage, "ValidationMessage");
    }

    [Fact]
    public void ValidateWith_AttributeAndMessage_UsesTheAttributesTokens()
    {
        var sut = new ViewModelField<int>(500) { LabelText = "Age" }
            .ValidateWith(new RangeAttribute(1, 120), "{0} must be from {1} to {2}.");

        sut.Validate();

        AssertThat.AreEqual("Age must be from 1 to 120.", sut.ValidationMessage, "ValidationMessage");
    }

    [Fact]
    public void ValidateWith_SeveralAttributes_EachAddsItsOwnMessage()
    {
        var sut = new ViewModelField<string>("not an email address at all") { LabelText = "Email" }
            .ValidateWith(new EmailAddressAttribute(), "{0} does not look like an email address.")
            .ValidateWith(new StringLengthAttribute(10));

        sut.Validate();

        AssertThat.AreEqual(2, sut.Messages.Count, "Messages count");
        AssertThat.AreEqual(
            "Email does not look like an email address.", sut.Messages[0].Message, "First message");
    }

    [Fact]
    public void ValidateWith_Attribute_EmptyTextIsLeftToRequired()
    {
        var optional = new ViewModelField<string>(string.Empty) { LabelText = "Email" }
            .ValidateWith(new EmailAddressAttribute())
            .ValidateWith(new StringLengthAttribute(50) { MinimumLength = 5 })
            .ValidateWith(new RegularExpressionAttribute("^x+$"));

        AssertThat.IsTrue(optional.Validate(), "An empty optional field should pass every attribute but Required.");

        var required = new ViewModelField<string>(string.Empty) { LabelText = "Email" }
            .ValidateWith(new RequiredAttribute())
            .ValidateWith(new EmailAddressAttribute());

        required.Validate();

        var message = required.Messages.ShouldHaveSingleElement("Only Required should complain about an empty field.");
        AssertThat.AreEqual("The Email field is required.", message.Message, "Message");

        required.Value = "not an email";
        required.Validate();

        AssertThat.AreEqual(
            "The Email field is not a valid e-mail address.", required.ValidationMessage, "A value that is not an email");
    }

    [Fact]
    public void ValidateWith_AttributeThatNeedsAValidationContext_Works()
    {
        var sut = new ViewModelField<string>("abc") { LabelText = "Code" }
            .ValidateWith(new NeedsContextAttribute());

        sut.Validate();

        AssertThat.AreEqual("Code is not xyz.", sut.ValidationMessage, "ValidationMessage");
    }

    private class NeedsContextAttribute : ValidationAttribute
    {
        public override bool RequiresValidationContext => true;

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            return (value as string) == "xyz" ?
                ValidationResult.Success :
                new ValidationResult($"{validationContext.DisplayName} is not xyz.");
        }
    }

    [Fact]
    public void ValidateWith_NullArguments_Throw()
    {
        var sut = new ViewModelField<string>();

        Assert.Throws<ArgumentNullException>(() => sut.ValidateWith((IFieldValidator<string>)null!));
        Assert.Throws<ArgumentNullException>(() => sut.ValidateWith((Func<string, bool>)null!, "x"));
        Assert.Throws<ArgumentNullException>(() => sut.ValidateWith((ValidationAttribute)null!));
    }

    [Fact]
    public void IValidatableField_LetsAViewModelValidateFieldsOfDifferentTypes()
    {
        var name = new ViewModelField<string>(string.Empty)
            .ValidateWith(value => value.Length > 0, "Required.");
        var age = new ViewModelField<int>(30).ValidateRange(1, 120);
        var fields = new IValidatableField[] { name, age };

        var results = fields.Select(x => x.Validate()).ToList();

        AssertThat.IsFalse(results[0], "name");
        AssertThat.IsTrue(results[1], "age");
        AssertThat.IsFalse(fields.All(x => x.IsValid), "Not every field should be valid.");
    }

    [Fact]
    public void LabelText_WhenSet_RaisesPropertyChanged()
    {
        var sut = new ViewModelField<string>();
        var tester = new NotifyPropertyChangedTester(sut);

        AssertThat.AreEqual(string.Empty, sut.LabelText, "LabelText should start empty.");

        sut.LabelText = "First name";

        tester.AssertChange(nameof(sut.LabelText));
        AssertThat.AreEqual("First name", sut.LabelText, "LabelText");
    }

    [Fact]
    public void LabelText_OnAListViewModel_RaisesPropertyChanged()
    {
        var sut = new SingleSelectListViewModel(new List<ISelectableItem>());
        var tester = new NotifyPropertyChangedTester(sut);

        sut.LabelText = "Country";

        tester.AssertChange(nameof(sut.LabelText));
        AssertThat.AreEqual("Country", sut.LabelText, "LabelText");
    }
}
