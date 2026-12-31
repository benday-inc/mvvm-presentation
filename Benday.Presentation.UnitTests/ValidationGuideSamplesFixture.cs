using System.ComponentModel.DataAnnotations;

namespace Benday.Presentation.UnitTests;

/// <summary>
/// The samples in docfx_project/articles/validation.md, compiled and run, so that the
/// guide cannot drift away from the code. When a sample changes here, change the guide.
/// </summary>
public class ValidationGuideSamplesFixture
{
    // ---- "A whole form"

    public class SignUpViewModel
    {
        public SignUpViewModel()
        {
            Email = new ViewModelField<string>(string.Empty) { LabelText = "Email" }
                .ValidateWith(new RequiredAttribute())
                .ValidateWith(new EmailAddressAttribute(), "{0} does not look like an email address.");

            Age = new ViewModelField<int>(0) { LabelText = "Age" }
                .ValidateRange(18, 120, "{0} must be from 18 to 120.");

            Password = new ViewModelField<string>(string.Empty) { LabelText = "Password" }
                .ValidateWith(value => value.Length >= 8, "{0} needs at least 8 characters.");

            // a rule can look at another field
            ConfirmPassword = new ViewModelField<string>(string.Empty) { LabelText = "Confirm password" }
                .ValidateWith(value => value == Password.Value, "The passwords do not match.");
        }

        public ViewModelField<string> Email { get; }
        public ViewModelField<int> Age { get; }
        public ViewModelField<string> Password { get; }
        public ViewModelField<string> ConfirmPassword { get; }

        public bool Save()
        {
            var fields = new IValidatableField[] { Email, Age, Password, ConfirmPassword };

            // ToList() runs every field's rules, so every field shows its messages.
            // fields.All(field => field.Validate()) would stop at the first failure.
            var results = fields.Select(field => field.Validate()).ToList();

            if (results.Contains(false))
            {
                return false;
            }

            // save Email.Value, Age.Value and Password.Value somewhere

            return true;
        }
    }

    [Fact]
    public void WholeForm_SaveOnAnEmptyFormShowsEveryMessage()
    {
        var viewModel = new SignUpViewModel();

        var saved = viewModel.Save();

        AssertThat.IsFalse(saved, "An empty form should not save.");
        AssertThat.AreEqual("The Email field is required.", viewModel.Email.ValidationMessage, "Email");
        AssertThat.AreEqual("Age must be from 18 to 120.", viewModel.Age.ValidationMessage, "Age");
        AssertThat.AreEqual("Password needs at least 8 characters.", viewModel.Password.ValidationMessage, "Password");
        AssertThat.IsTrue(viewModel.ConfirmPassword.IsValid, "Two empty passwords match.");
    }

    [Fact]
    public void WholeForm_EachRuleReportsItsOwnMessage()
    {
        var viewModel = new SignUpViewModel();
        viewModel.Email.Value = "not an email";
        viewModel.Age.Value = 30;
        viewModel.Password.Value = "correct horse";
        viewModel.ConfirmPassword.Value = "correct house";

        var saved = viewModel.Save();

        AssertThat.IsFalse(saved, "Save");
        AssertThat.AreEqual("Email does not look like an email address.", viewModel.Email.ValidationMessage, "Email");
        AssertThat.IsTrue(viewModel.Age.IsValid, "Age");
        AssertThat.IsTrue(viewModel.Password.IsValid, "Password");
        AssertThat.AreEqual("The passwords do not match.", viewModel.ConfirmPassword.ValidationMessage, "Confirm password");
    }

    [Fact]
    public void WholeForm_AValidFormSaves()
    {
        var viewModel = new SignUpViewModel();
        viewModel.Email.Value = "ada@example.com";
        viewModel.Age.Value = 36;
        viewModel.Password.Value = "correct horse";
        viewModel.ConfirmPassword.Value = "correct horse";

        AssertThat.IsTrue(viewModel.Save(), "A valid form should save.");
    }

    // ---- "Testing your validation"

    [Fact]
    public void Save_WithAnAgeThatIsNotANumber_DoesNotSave()
    {
        using var culture = new CultureScope();

        var viewModel = new SignUpViewModel();
        viewModel.Email.Value = "ada@example.com";
        viewModel.Password.Value = "correct horse";
        viewModel.ConfirmPassword.Value = "correct horse";

        viewModel.Age.Text = "thirty-six";

        AssertThat.IsFalse(viewModel.Save(), "Save");
        AssertThat.AreEqual("Enter a whole number.", viewModel.Age.ValidationMessage, "Age");
    }

    // ---- "What the user types"

    [Fact]
    public void TypedInput_TextThatIsNotANumber()
    {
        using var culture = new CultureScope();

        var age = new ViewModelField<int>(36);

        age.Text = "36abc";          // what a text box does as the user types

        AssertThat.AreEqual(36, age.Value, "Value");                 // the last good value
        AssertThat.IsTrue(age.HasInputError, "HasInputError");
        AssertThat.IsFalse(age.IsValid, "IsValid");
        AssertThat.AreEqual("Enter a whole number.", age.ValidationMessage, "ValidationMessage");
        AssertThat.IsFalse(age.Validate(), "Validate");              // false until the text is fixed

        age.Text = "37";

        AssertThat.AreEqual(37, age.Value, "Value");
        AssertThat.IsTrue(age.IsValid, "IsValid");
    }

    [Fact]
    public void TypedInput_YourOwnInputErrorMessage()
    {
        using var culture = new CultureScope();

        var age = new ViewModelField<int>(0)
        {
            InputErrorMessage = "Age is a whole number of years."
        };

        age.Text = "thirty";

        AssertThat.AreEqual("Age is a whole number of years.", age.ValidationMessage, "ValidationMessage");
    }

    [Fact]
    public void TypedInput_ANullableFieldTakesEmptyText()
    {
        using var culture = new CultureScope();

        var floor = new ViewModelField<int?>();

        floor.Text = "12";
        AssertThat.AreEqual(12, floor.Value, "Value");

        floor.Text = string.Empty;
        AssertThat.IsFalse(floor.Value.HasValue, "Empty text should be null.");
        AssertThat.IsTrue(floor.IsValid, "Empty text is not an error in a nullable field.");
    }

    [Fact]
    public void TypedInput_Currency()
    {
        using var culture = new CultureScope();

        var price = new ViewModelField<decimal>(19.99m)
        {
            LabelText = "Price",
            TextConverter = new CurrencyTextConverter()
        };

        AssertThat.AreEqual("$19.99", price.Text, "Text");

        price.Text = "25.5";         // typed
        price.FormatText();          // what a TextboxField does when the user leaves it

        AssertThat.AreEqual(25.5m, price.Value, "Value");
        AssertThat.AreEqual("$25.50", price.Text, "Text");

        price.Text = "25.555";

        AssertThat.AreEqual("Enter an amount with no more than 2 decimal places.", price.ValidationMessage, "ValidationMessage");
    }

    [Fact]
    public void TypedInput_AFormat()
    {
        using var culture = new CultureScope();

        var startsAt = new ViewModelField<DateTime>(new DateTime(2027, 1, 15, 9, 30, 0))
        {
            // "g" is the short date and the short time
            TextConverter = new ParsableTextConverter<DateTime>("Enter a date and a time.", "g")
        };

        AssertThat.AreEqual("1/15/2027 9:30 AM", startsAt.Text.Replace('\u202f', ' '), "Text");
    }

    // ---- "A converter of your own"

    public readonly record struct PostalCode(string Value)
    {
        public override string ToString()
        {
            return Value;
        }
    }

    public class PostalCodeTextConverter : IFieldTextConverter<PostalCode>
    {
        public string InputErrorMessage => "Enter a postal code like K1A 0B1.";

        public string ToText(PostalCode value)
        {
            return value.Value ?? string.Empty;
        }

        public bool TryParse(string text, out PostalCode value)
        {
            var letters = text.Replace(" ", string.Empty).ToUpperInvariant();

            var isValid = letters.Length == 6 &&
                char.IsLetter(letters[0]) && char.IsDigit(letters[1]) && char.IsLetter(letters[2]) &&
                char.IsDigit(letters[3]) && char.IsLetter(letters[4]) && char.IsDigit(letters[5]);

            value = isValid ? new PostalCode($"{letters[..3]} {letters[3..]}") : default;

            return isValid;
        }
    }

    [Fact]
    public void YourOwnConverter_AValueObjectField()
    {
        var postalCode = new ViewModelField<PostalCode>
        {
            LabelText = "Postal code",
            TextConverter = new PostalCodeTextConverter()
        };

        postalCode.Text = "k1a0b1";
        postalCode.FormatText();

        AssertThat.AreEqual(new PostalCode("K1A 0B1"), postalCode.Value, "Value");
        AssertThat.AreEqual("K1A 0B1", postalCode.Text, "Text");

        postalCode.Text = "12345";

        AssertThat.AreEqual("Enter a postal code like K1A 0B1.", postalCode.ValidationMessage, "ValidationMessage");
        AssertThat.AreEqual(new PostalCode("K1A 0B1"), postalCode.Value, "Value should stay at the last good value.");
    }

    // testing.md: a converter is tested without a field

    [Theory]
    [InlineData("K1A 0B1", true)]
    [InlineData("k1a0b1", true)]
    [InlineData("12345", false)]
    [InlineData("", false)]
    public void PostalCodeTextConverter_AcceptsOnlyPostalCodes(string text, bool expected)
    {
        var sut = new PostalCodeTextConverter();

        Assert.Equal(expected, sut.TryParse(text, out _));
    }

    [Fact]
    public void PostalCodeTextConverter_TidiesWhatWasTyped()
    {
        var sut = new PostalCodeTextConverter();

        sut.TryParse("k1a0b1", out var value);

        Assert.Equal("K1A 0B1", sut.ToText(value));
    }

    // testing.md: pinning the culture

    [Fact]
    public void Price_InGermany_UsesACommaAndTheEuro()
    {
        using var culture = new CultureScope("de-DE");

        var price = new ViewModelField<decimal>(0m) { TextConverter = new CurrencyTextConverter() };

        price.Text = "25,5";
        price.FormatText();

        Assert.Equal(25.5m, price.Value);
        Assert.Equal("25,50 €", price.Text.Replace('\u00a0', ' '));
    }

    // testing.md: every field shows its messages

    [Fact]
    public void Save_OnAnEmptyForm_ShowsAMessageOnEveryFieldThatNeedsOne()
    {
        var viewModel = new SignUpViewModel();

        viewModel.Save();

        // a Save that stops at the first failure would leave the later fields looking fine
        Assert.False(viewModel.Email.IsValid);
        Assert.False(viewModel.Age.IsValid);
        Assert.False(viewModel.Password.IsValid);
    }

    // testing.md: which kind of message

    [Fact]
    public void Age_TextThatIsNotANumber_IsAnInputErrorAndNotARuleFailure()
    {
        using var culture = new CultureScope();

        var viewModel = new SignUpViewModel();

        viewModel.Age.Text = "abc";
        viewModel.Age.Validate();

        var message = Assert.Single(viewModel.Age.Messages);
        Assert.Equal(FieldMessageSource.Input, message.Source);
    }

    // ---- "Rules"

    [Fact]
    public void Rules_AFunction()
    {
        var userName = new ViewModelField<string>(string.Empty) { LabelText = "User name" }
            .ValidateWith(value => value.Length >= 3, "{0} needs at least 3 characters.");

        AssertThat.IsTrue(userName.IsValid, "Nothing runs until Validate() is called.");

        userName.Validate();

        AssertThat.AreEqual("User name needs at least 3 characters.", userName.ValidationMessage, "ValidationMessage");
    }

    [Fact]
    public void Rules_ARange()
    {
        var quantity = new ViewModelField<int>(0).ValidateRange(1, 99);

        var delivery = new ViewModelField<DateOnly>(new DateOnly(2026, 12, 31)) { LabelText = "Delivery date" }
            .ValidateRange(new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31), "{0} must be in 2027.");

        quantity.Validate();
        delivery.Validate();

        AssertThat.AreEqual("Enter a value from 1 to 99.", quantity.ValidationMessage, "quantity");
        AssertThat.AreEqual("Delivery date must be in 2027.", delivery.ValidationMessage, "delivery");
    }

    [Fact]
    public void Rules_DataAnnotations()
    {
        var name = new ViewModelField<string>(string.Empty) { LabelText = "Name" }
            .ValidateWith(new RequiredAttribute())
            .ValidateWith(new StringLengthAttribute(50));

        var rating = new ViewModelField<int>(11) { LabelText = "Rating" }
            .ValidateWith(new RangeAttribute(1, 10));

        var code = new ViewModelField<string>("abc") { LabelText = "Code" }
            .ValidateWith(new RegularExpressionAttribute("^[A-Z]{3}-[0-9]{4}$"), "{0} looks like ABC-1234.");

        var stars = new ViewModelField<int>(9) { LabelText = "Stars" }
            .ValidateWith(new RangeAttribute(1, 5), "{0} must be from {1} to {2}.");

        name.Validate();
        rating.Validate();
        code.Validate();
        stars.Validate();

        AssertThat.AreEqual("The Name field is required.", name.ValidationMessage, "name");
        AssertThat.AreEqual("The field Rating must be between 1 and 10.", rating.ValidationMessage, "rating");
        AssertThat.AreEqual("Code looks like ABC-1234.", code.ValidationMessage, "code");
        AssertThat.AreEqual("Stars must be from 1 to 5.", stars.ValidationMessage, "stars");
    }

    public class StrongPasswordValidator : IFieldValidator<string>
    {
        public IEnumerable<string> Validate(string value)
        {
            if (value.Length < 8)
            {
                yield return "{0} needs at least 8 characters.";
            }

            if (value.Any(char.IsDigit) == false)
            {
                yield return "{0} needs a digit.";
            }
        }
    }

    [Fact]
    public void Rules_AValidatorClass()
    {
        var password = new ViewModelField<string>("secret") { LabelText = "Password" }
            .ValidateWith(new StrongPasswordValidator());

        password.Validate();

        AssertThat.AreEqual(2, password.Messages.Count, "Messages count");
        AssertThat.AreEqual(
            "Password needs at least 8 characters." + Environment.NewLine + "Password needs a digit.",
            password.ValidationMessage,
            "ValidationMessage");
    }

    [Fact]
    public void Rules_AValidatorClassHasItsOwnTests()
    {
        var sut = new StrongPasswordValidator();

        AssertThat.AreEqual(0, sut.Validate("correct horse 1").Count(), "A strong password");
        AssertThat.AreEqual(2, sut.Validate("secret").Count(), "A weak password");
    }

    [Fact]
    public void Rules_AsTheUserTypes()
    {
        using var culture = new CultureScope();

        var quantity = new ViewModelField<int>(1) { ValidateOnValueChanged = true }
            .ValidateRange(1, 99);

        quantity.Text = "500";

        AssertThat.AreEqual("Enter a value from 1 to 99.", quantity.ValidationMessage, "ValidationMessage");

        quantity.Text = "50";

        AssertThat.IsTrue(quantity.IsValid, "IsValid");
    }

    // ---- "Errors that only the view model knows"

    [Fact]
    public void ViewModelErrors_AddErrorAndClearErrors()
    {
        var email = new ViewModelField<string>("ada@example.com") { LabelText = "Email" }
            .ValidateWith(new EmailAddressAttribute());

        // the server said no
        email.AddError("That email is already registered.");

        AssertThat.IsFalse(email.IsValid, "IsValid");
        AssertThat.AreEqual("That email is already registered.", email.ValidationMessage, "ValidationMessage");
        AssertThat.IsFalse(email.Validate(), "The rules pass, but the added error is still there.");

        // the user changed the email, or tried again
        email.ClearErrors();

        AssertThat.IsTrue(email.IsValid, "IsValid");
    }

    [Fact]
    public void ViewModelErrors_TheOldWayStillWorks()
    {
        var firstName = new ViewModelField<string>(string.Empty);

        firstName.IsValid = !string.IsNullOrWhiteSpace(firstName.Value);
        firstName.ValidationMessage = "First name is required.";

        AssertThat.IsFalse(firstName.IsValid, "IsValid");
        AssertThat.AreEqual("First name is required.", firstName.ValidationMessage, "ValidationMessage");

        firstName.Value = "Ada";
        firstName.IsValid = true;

        AssertThat.IsTrue(firstName.IsValid, "IsValid");
    }

    // ---- "Reading the messages"

    [Fact]
    public void Messages_EachHasASource()
    {
        using var culture = new CultureScope();

        var age = new ViewModelField<int>(5) { LabelText = "Age" }.ValidateRange(18, 120);

        age.Validate();
        age.AddError("Ask a parent first.");
        age.Text = "five";

        var sources = age.Messages.Select(message => message.Source).ToList();

        AssertThat.AreEqual(3, sources.Count, "Messages count");
        AssertThat.AreEqual(FieldMessageSource.Input, sources[0], "First");
        AssertThat.AreEqual(FieldMessageSource.Rule, sources[1], "Second");
        AssertThat.AreEqual(FieldMessageSource.Manual, sources[2], "Third");

        // while the text does not parse, the control shows only that
        AssertThat.AreEqual("Enter a whole number.", age.ValidationMessage, "ValidationMessage");
    }
}
