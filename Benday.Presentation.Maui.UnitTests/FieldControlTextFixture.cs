using Benday.Presentation.Controls;

namespace Benday.Presentation.Maui.UnitTests;

/// <summary>
/// The text controls bind to the view model's Text, and every control can take its
/// label from the view model.
/// </summary>
public class FieldControlTextFixture
{
    private static FieldControlBase[] CreateEveryFieldControl()
    {
        return
        [
            new TextboxField(),
            new TextEditorField(),
            new ComboboxField(),
            new ListboxField(),
            new LabelField()
        ];
    }

    [Fact]
    public void TextboxField_IntField_ShowsTheValueAndUpdatesIt()
    {
        MauiTestApplication.Create();
        var field = new ViewModelField<int>(123);
        var sut = new TextboxField { BindingContext = field };
        var textbox = sut.FindByName<Entry>("_Textbox");

        AssertThat.AreEqual("123", textbox.Text, "Textbox text");

        textbox.Text = "456";

        AssertThat.AreEqual(456, field.Value, "View model value");
    }

    [Fact]
    public void TextboxField_IntFieldWithTextThatIsNotANumber_ShowsTheInputErrorAndKeepsTheValue()
    {
        MauiTestApplication.Create();
        var field = new ViewModelField<int>(123);
        var sut = new TextboxField { BindingContext = field };
        var textbox = sut.FindByName<Entry>("_Textbox");
        var message = sut.FindByName<Label>("_ValidationMessage");

        textbox.Text = "123abc";

        AssertThat.AreEqual(123, field.Value, "The view model should keep its last good value.");
        AssertThat.AreEqual("123abc", textbox.Text, "The text box should keep what was typed.");
        AssertThat.IsTrue(message.IsVisible, "The input error should be visible.");
        AssertThat.AreEqual(field.InputErrorMessage, message.Text, "The input error message");

        textbox.Text = "124";

        AssertThat.AreEqual(124, field.Value, "View model value");
        AssertThat.IsFalse(message.IsVisible, "The input error should be gone.");
    }

    [Fact]
    public void TextboxField_WhenTheValueIsSetFromCode_ShowsIt()
    {
        MauiTestApplication.Create();
        var field = new ViewModelField<int>(1);
        var sut = new TextboxField { BindingContext = field };
        var textbox = sut.FindByName<Entry>("_Textbox");
        textbox.Text = "x";

        field.Value = 42;

        AssertThat.AreEqual("42", textbox.Text, "Textbox text");
    }

    [Fact]
    public void TextEditorField_StringField_ShowsTheValueAndUpdatesIt()
    {
        MauiTestApplication.Create();
        var field = new ViewModelField<string>("before");
        var sut = new TextEditorField { BindingContext = field };
        var textbox = sut.FindByName<Editor>("_Textbox");

        AssertThat.AreEqual("before", textbox.Text, "Editor text");

        textbox.Text = "after";

        AssertThat.AreEqual("after", field.Value, "View model value");
    }

    [Fact]
    public void LabelField_ShowsTheFieldsText()
    {
        MauiTestApplication.Create();
        var field = new ViewModelField<int>(123);
        var sut = new LabelField { BindingContext = field };
        var value = sut.FindByName<Label>("_Value");

        AssertThat.AreEqual("123", value.Text, "Value label");

        field.Value = 456;

        AssertThat.AreEqual("456", value.Text, "Value label after a change");
    }

    [Fact]
    public void ValidationMessage_ShowsAFailedRule()
    {
        MauiTestApplication.Create();
        var field = new ViewModelField<int>(500) { LabelText = "Age" }
            .ValidateRange(1, 120, "{0} must be from 1 to 120.");
        var sut = new TextboxField { BindingContext = field };
        var message = sut.FindByName<Label>("_ValidationMessage");

        field.Validate();

        AssertThat.IsTrue(message.IsVisible, "The message should be visible.");
        AssertThat.AreEqual("Age must be from 1 to 120.", message.Text, "The message");
    }

    [Fact]
    public void LabelText_ComesFromTheViewModel()
    {
        MauiTestApplication.Create();

        foreach (var control in CreateEveryFieldControl())
        {
            var field = new ViewModelField<string>("value") { LabelText = "First Name" };

            control.BindingContext = field;

            AssertThat.AreEqual("First Name", control.FindByName<Label>("_Label").Text,
                $"{control.GetType().Name} should show the view model's label.");

            field.LabelText = "Given Name";

            AssertThat.AreEqual("Given Name", control.FindByName<Label>("_Label").Text,
                $"{control.GetType().Name} should follow the view model's label.");
        }
    }

    [Fact]
    public void LabelText_OnTheControl_WinsOverTheViewModel()
    {
        MauiTestApplication.Create();

        foreach (var control in CreateEveryFieldControl())
        {
            control.LabelText = "From the control";
            control.BindingContext = new ViewModelField<string>("value") { LabelText = "From the view model" };

            AssertThat.AreEqual("From the control", control.FindByName<Label>("_Label").Text,
                $"{control.GetType().Name} should show its own label.");

            control.LabelText = string.Empty;

            AssertThat.AreEqual("From the view model", control.FindByName<Label>("_Label").Text,
                $"{control.GetType().Name} should fall back to the view model's label.");
        }
    }

    [Fact]
    public void LabelText_ComesFromAListViewModel()
    {
        MauiTestApplication.Create();
        var list = new SingleSelectListViewModel(new List<ISelectableItem>()) { LabelText = "Country" };

        var combobox = new ComboboxField { BindingContext = list };
        var listbox = new ListboxField { BindingContext = list };

        AssertThat.AreEqual("Country", combobox.FindByName<Label>("_Label").Text, "ComboboxField label");
        AssertThat.AreEqual("Country", listbox.FindByName<Label>("_Label").Text, "ListboxField label");
    }

    [Fact]
    public void LabelText_WhenTheViewModelHasNone_KeepsTheControlsLabel()
    {
        MauiTestApplication.Create();

        foreach (var control in CreateEveryFieldControl())
        {
            control.LabelText = "From the control";

            control.BindingContext = new ViewModelWithoutLabelText();

            AssertThat.AreEqual("From the control", control.FindByName<Label>("_Label").Text,
                $"{control.GetType().Name} should keep its own label.");
        }
    }

    private class ViewModelWithoutLabelText
    {
        public string Value { get; set; } = "value";
    }
}
