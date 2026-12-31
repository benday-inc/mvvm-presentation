namespace Benday.Presentation.UnitTests;

public class ViewModelFieldMessagesFixture
{
    [Fact]
    public void NewField_HasNoMessages()
    {
        var sut = new ViewModelField<string>();

        sut.Messages.ShouldBeEmpty("A new field should have no messages.");
        AssertThat.IsTrue(sut.IsValid, "IsValid");
        AssertThat.AreEqual(string.Empty, sut.ValidationMessage, "ValidationMessage");
    }

    [Fact]
    public void IsValidFalse_AddsOneManualMessageWithTheValidationMessage()
    {
        var sut = new ViewModelField<string>();

        sut.IsValid = false;
        sut.ValidationMessage = "Already taken.";

        var message = sut.Messages.ShouldHaveSingleElement("There should be one message.");
        AssertThat.AreEqual("Already taken.", message.Message, "Message");
        AssertThat.AreEqual(FieldMessageSource.Manual, message.Source, "Source");
        AssertThat.IsFalse(sut.IsValid, "IsValid");
        AssertThat.AreEqual("Already taken.", sut.ValidationMessage, "ValidationMessage");
    }

    [Fact]
    public void ValidationMessageThenIsValidFalse_GivesTheSameResult()
    {
        var sut = new ViewModelField<string>();

        sut.ValidationMessage = "Already taken.";
        sut.IsValid = false;

        var message = sut.Messages.ShouldHaveSingleElement("There should be one message.");
        AssertThat.AreEqual("Already taken.", message.Message, "Message");
    }

    [Fact]
    public void IsValidFalseTwice_StillHasOneMessage()
    {
        var sut = new ViewModelField<string>();

        sut.IsValid = false;
        sut.IsValid = false;

        sut.Messages.ShouldHaveSingleElement("Setting IsValid to false twice should not add a second message.");
    }

    [Fact]
    public void IsValidTrue_RemovesTheMessage()
    {
        var sut = new ViewModelField<string>();
        sut.IsValid = false;
        sut.ValidationMessage = "Already taken.";

        sut.IsValid = true;

        sut.Messages.ShouldBeEmpty("The message should be gone.");
        AssertThat.IsTrue(sut.IsValid, "IsValid");
    }

    [Fact]
    public void ValidationMessage_OnAValidField_ReturnsTheLastMessageThatWasSet()
    {
        var sut = new ViewModelField<string>();

        sut.ValidationMessage = "Required";

        AssertThat.IsTrue(sut.IsValid, "Setting a message should not make the field invalid.");
        AssertThat.AreEqual("Required", sut.ValidationMessage, "ValidationMessage should read back as it was set.");
    }

    [Fact]
    public void IsValidAndValidationMessage_RaisePropertyChangedEvenWhenUnchanged()
    {
        var sut = new ViewModelField<string>();
        var tester = new NotifyPropertyChangedTester(sut);

        sut.IsValid = true;
        sut.ValidationMessage = string.Empty;

        tester.AssertChange(nameof(sut.IsValid));
        tester.AssertChange(nameof(sut.ValidationMessage));
    }

    [Fact]
    public void AddError_AddsAManualMessage()
    {
        var sut = new ViewModelField<string>();
        var tester = new NotifyPropertyChangedTester(sut);

        sut.AddError("Already taken.");
        sut.AddError("Too short.");

        AssertThat.AreEqual(2, sut.Messages.Count, "Messages count");
        sut.Messages.ShouldAllSatisfy(
            x => AssertThat.AreEqual(FieldMessageSource.Manual, x.Source, "Source"),
            "Every message should be a manual one.");
        AssertThat.IsFalse(sut.IsValid, "IsValid");
        tester.AssertChange(nameof(sut.IsValid));
        tester.AssertChange(nameof(sut.ValidationMessage));
        tester.AssertChange(nameof(sut.Messages));
    }

    [Fact]
    public void ValidationMessage_WithSeveralMessages_IsOnePerLine()
    {
        var sut = new ViewModelField<string>();

        sut.AddError("Already taken.");
        sut.AddError("Too short.");

        AssertThat.AreEqual(
            "Already taken." + Environment.NewLine + "Too short.",
            sut.ValidationMessage,
            "ValidationMessage");
    }

    [Fact]
    public void IsValidTrue_DoesNotRemoveMessagesAddedWithAddError()
    {
        var sut = new ViewModelField<string>();
        sut.AddError("Already taken.");
        sut.IsValid = false;
        sut.ValidationMessage = "Set by hand.";

        sut.IsValid = true;

        var message = sut.Messages.ShouldHaveSingleElement("The added message should remain.");
        AssertThat.AreEqual("Already taken.", message.Message, "Message");
        AssertThat.IsFalse(sut.IsValid, "IsValid");
    }

    [Fact]
    public void ClearErrors_RemovesEveryManualMessage()
    {
        var sut = new ViewModelField<string>();
        sut.AddError("Already taken.");
        sut.IsValid = false;
        sut.ValidationMessage = "Set by hand.";

        sut.ClearErrors();

        sut.Messages.ShouldBeEmpty("Every manual message should be gone.");
        AssertThat.IsTrue(sut.IsValid, "IsValid");
    }

    [Fact]
    public void ClearErrors_DoesNotRemoveAnInputErrorOrARuleMessage()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<int>(5).ValidateRange(1, 3);
        sut.Validate();
        sut.Text = "x";
        sut.AddError("Set by hand.");

        sut.ClearErrors();

        AssertThat.AreEqual(2, sut.Messages.Count, "Messages count");
        AssertThat.AreEqual(FieldMessageSource.Input, sut.Messages[0].Source, "First message");
        AssertThat.AreEqual(FieldMessageSource.Rule, sut.Messages[1].Source, "Second message");
    }

    [Fact]
    public void IsValid_ReadsFalseAfterBeingSetToTrueWhileThereIsAnInputError()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<int>(1);
        sut.Text = "x";

        sut.IsValid = true;

        AssertThat.IsFalse(sut.IsValid, "An input error should keep the field invalid.");
    }

    [Fact]
    public void ValidationMessage_WithAnInputError_IsTheInputErrorAlone()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<int>(1);
        sut.AddError("Already taken.");

        sut.Text = "x";

        AssertThat.AreEqual("Enter a whole number.", sut.ValidationMessage, "ValidationMessage");
        AssertThat.AreEqual(2, sut.Messages.Count, "Both messages should still be in the list.");
        AssertThat.AreEqual(FieldMessageSource.Input, sut.Messages[0].Source, "The input error should be first.");
    }

    [Fact]
    public void Parsing_DoesNotRemoveAManualMessage()
    {
        using var culture = new CultureScope();
        var sut = new ViewModelField<int>(1);
        sut.IsValid = false;
        sut.ValidationMessage = "Already taken.";

        sut.Text = "x";
        sut.Text = "2";

        AssertThat.IsFalse(sut.IsValid, "The manual message should survive a good parse.");
        AssertThat.AreEqual("Already taken.", sut.ValidationMessage, "ValidationMessage");
    }
}
