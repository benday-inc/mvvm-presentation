using System.Windows;
using System.Windows.Controls;
using Benday.Presentation.Wpf.Controls;

namespace Benday.Presentation.Wpf.UnitTests;

/// <summary>
/// Creates the real controls, gives them real view models and checks what the
/// bindings did, in both directions.
/// </summary>
public class FieldControlFixture
{
    private static T Find<T>(FrameworkElement control, string name) where T : class
    {
        var found = control.FindName(name) as T;

        AssertThat.IsNotNull(found, $"Could not find a {typeof(T).Name} named '{name}'.");

        return found;
    }

    /// <summary>
    /// Lays the control out the way a window would, so bindings and styles are live.
    /// </summary>
    private static void Layout(FrameworkElement control)
    {
        control.Measure(new Size(400, 600));
        control.Arrange(new Rect(0, 0, 400, 600));
        control.UpdateLayout();

        StaThread.DoEvents();
    }

    private static SingleSelectListViewModel CreateList()
    {
        return new SingleSelectListViewModel(new[]
        {
            new SelectableItem(false, "Item 1"),
            new SelectableItem(true, "Item 2"),
            new SelectableItem(false, "Item 3")
        });
    }

    [Fact]
    public void TextboxField_ShowsLabelAndValue()
    {
        StaThread.Run(() =>
        {
            var field = new ViewModelField<string>("hello");
            var sut = new TextboxField { LabelText = "First Name", DataContext = field };
            Layout(sut);

            AssertThat.AreEqual("First Name", Find<TextBlock>(sut, "_Label").Text, "Label text");
            AssertThat.AreEqual("hello", Find<TextBox>(sut, "_Textbox").Text, "Textbox text");
        });
    }

    [Fact]
    public void TextboxField_TypingUpdatesTheViewModelImmediately()
    {
        StaThread.Run(() =>
        {
            var field = new ViewModelField<string>(string.Empty);
            var sut = new TextboxField { DataContext = field };
            Layout(sut);

            Find<TextBox>(sut, "_Textbox").Text = "typed";

            AssertThat.AreEqual("typed", field.Value, "View model value");
        });
    }

    [Fact]
    public void TextboxField_ViewModelChangeUpdatesTheTextbox()
    {
        StaThread.Run(() =>
        {
            var field = new ViewModelField<string>("before");
            var sut = new TextboxField { DataContext = field };
            Layout(sut);

            field.Value = "after";
            StaThread.DoEvents();

            AssertThat.AreEqual("after", Find<TextBox>(sut, "_Textbox").Text, "Textbox text");
        });
    }

    [Fact]
    public void TextboxField_IntField_ConvertsBothWays()
    {
        StaThread.Run(() =>
        {
            var field = new ViewModelField<int>(123);
            var sut = new TextboxField { DataContext = field };
            Layout(sut);
            var textbox = Find<TextBox>(sut, "_Textbox");

            AssertThat.AreEqual("123", textbox.Text, "Textbox text");

            textbox.Text = "456";

            AssertThat.AreEqual(456, field.Value, "View model value");
        });
    }

    [Fact]
    public void FieldControl_HidesWhenIsVisibleIsFalse()
    {
        StaThread.Run(() =>
        {
            var field = new ViewModelField<string>("hello");
            var sut = new TextboxField { DataContext = field };
            Layout(sut);

            AssertThat.AreEqual(Visibility.Visible, sut.Visibility, "Visible to start with");

            field.IsVisible = false;
            StaThread.DoEvents();

            AssertThat.AreEqual(Visibility.Collapsed, sut.Visibility, "Collapsed when IsVisible is false");

            field.IsVisible = true;
            StaThread.DoEvents();

            AssertThat.AreEqual(Visibility.Visible, sut.Visibility, "Visible again");
        });
    }

    [Fact]
    public void FieldControl_DisablesWhenIsEnabledIsFalse()
    {
        StaThread.Run(() =>
        {
            var field = new ViewModelField<string>("hello");
            var sut = new TextboxField { DataContext = field };
            Layout(sut);
            var textbox = Find<TextBox>(sut, "_Textbox");

            AssertThat.IsTrue(textbox.IsEnabled, "Enabled to start with");

            field.IsEnabled = false;
            StaThread.DoEvents();

            AssertThat.IsFalse(textbox.IsEnabled, "Disabled when IsEnabled is false");
        });
    }

    [Fact]
    public void FieldControl_ShowsValidationMessageOnlyWhenInvalid()
    {
        StaThread.Run(() =>
        {
            var field = new ViewModelField<string>("hello");
            var sut = new TextboxField { DataContext = field };
            Layout(sut);
            var message = Find<TextBlock>(sut, "_ValidationMessage");

            AssertThat.AreEqual(Visibility.Collapsed, message.Visibility, "Hidden while valid");

            field.ValidationMessage = "Required";
            field.IsValid = false;
            StaThread.DoEvents();

            AssertThat.AreEqual(Visibility.Visible, message.Visibility, "Shown when invalid");
            AssertThat.AreEqual("Required", message.Text, "Message text");
        });
    }

    [Fact]
    public void FieldControl_WithNoDataContext_IsVisibleAndShowsNoValidationMessage()
    {
        StaThread.Run(() =>
        {
            var sut = new TextboxField { LabelText = "Unbound" };
            Layout(sut);

            AssertThat.AreEqual(Visibility.Visible, sut.Visibility, "Control visibility");
            AssertThat.AreEqual(Visibility.Collapsed,
                Find<TextBlock>(sut, "_ValidationMessage").Visibility, "Validation message visibility");
        });
    }

    [Fact]
    public void FieldControl_GetsTheDefaultStylesWithoutAnyApplicationSetup()
    {
        StaThread.Run(() =>
        {
            var sut = new TextboxField { DataContext = new ViewModelField<string>("hello") };
            Layout(sut);

            AssertThat.IsNotNull(Find<TextBlock>(sut, "_Label").Style, "Label style");
            AssertThat.IsNotNull(Find<TextBox>(sut, "_Textbox").Style, "Textbox style");
        });
    }

    [Fact]
    public void SetLabelText_NullBecomesEmptyString()
    {
        StaThread.Run(() =>
        {
            var sut = new LabelField();

            sut.SetLabelText(null!);

            AssertThat.AreEqual(string.Empty, sut.LabelText, "LabelText");
        });
    }

    [Fact]
    public void TextEditorField_IsMultiLineAndBindsTwoWay()
    {
        StaThread.Run(() =>
        {
            var field = new ViewModelField<string>("line 1");
            var sut = new TextEditorField { LabelText = "Notes", DataContext = field };
            Layout(sut);
            var textbox = Find<TextBox>(sut, "_Textbox");

            AssertThat.IsTrue(textbox.AcceptsReturn, "A text editor should accept the Enter key.");
            AssertThat.AreEqual("line 1", textbox.Text, "Textbox text");

            textbox.Text = "line 1\r\nline 2";

            AssertThat.AreEqual("line 1\r\nline 2", field.Value, "View model value");
        });
    }

    [Fact]
    public void LabelField_ShowsTheValueAndFollowsChanges()
    {
        StaThread.Run(() =>
        {
            var field = new ViewModelField<string>("first");
            var sut = new LabelField { LabelText = "Status", DataContext = field };
            Layout(sut);
            var value = Find<TextBlock>(sut, "_Value");

            AssertThat.AreEqual("first", value.Text, "Value text");

            field.Value = "second";
            StaThread.DoEvents();

            AssertThat.AreEqual("second", value.Text, "Value text after change");
        });
    }

    [Fact]
    public void ComboboxField_ShowsItemsAndTheSelectedItem()
    {
        StaThread.Run(() =>
        {
            var list = CreateList();
            var sut = new ComboboxField { LabelText = "Pick", DataContext = list };
            Layout(sut);
            var combobox = Find<ComboBox>(sut, "_Combobox");

            AssertThat.AreEqual(3, combobox.Items.Count, "Item count");
            AssertThat.AreSame(list.Items[1], combobox.SelectedItem, "The view model's selected item should be selected.");
        });
    }

    [Fact]
    public void ComboboxField_UserSelectionUpdatesTheViewModel()
    {
        StaThread.Run(() =>
        {
            var list = CreateList();
            var sut = new ComboboxField { DataContext = list };
            Layout(sut);

            Find<ComboBox>(sut, "_Combobox").SelectedItem = list.Items[2];
            StaThread.DoEvents();

            AssertThat.AreSame(list.Items[2], list.SelectedItem, "SelectedItem");
            AssertThat.IsTrue(list.Items[2].IsSelected, "The newly selected item");
            AssertThat.IsFalse(list.Items[1].IsSelected, "The previously selected item");
        });
    }

    [Fact]
    public void ComboboxField_ViewModelSelectionUpdatesTheCombobox()
    {
        StaThread.Run(() =>
        {
            var list = CreateList();
            var sut = new ComboboxField { DataContext = list };
            Layout(sut);

            list.Items[0].IsSelected = true;
            StaThread.DoEvents();

            AssertThat.AreSame(list.Items[0], Find<ComboBox>(sut, "_Combobox").SelectedItem, "Combobox selection");
        });
    }

    [Fact]
    public void ComboboxField_HidesWhenTheListIsNotVisible()
    {
        StaThread.Run(() =>
        {
            var list = CreateList();
            var sut = new ComboboxField { DataContext = list };
            Layout(sut);

            list.IsVisible = false;
            StaThread.DoEvents();

            AssertThat.AreEqual(Visibility.Collapsed, sut.Visibility, "Control visibility");
        });
    }

    [Fact]
    public void ComboboxField_DisabledTextIsGrey()
    {
        StaThread.Run(() =>
        {
            var list = CreateList();
            var sut = new ComboboxField { DataContext = list };
            Layout(sut);
            var combobox = Find<ComboBox>(sut, "_Combobox");
            var enabledText = combobox.Foreground;

            list.IsEnabled = false;
            StaThread.DoEvents();

            AssertThat.IsFalse(combobox.IsEnabled, "Disabled when IsEnabled is false");
            AssertThat.AreSame(SystemColors.GrayTextBrush, combobox.Foreground,
                "A disabled combobox should show its text in the system's grey text color.");

            list.IsEnabled = true;
            StaThread.DoEvents();

            AssertThat.AreSame(enabledText, combobox.Foreground,
                "The text should go back to its normal color when the combobox is enabled again.");
        });
    }

    [Fact]
    public void ListboxField_SelectionWorksBothWays()
    {
        StaThread.Run(() =>
        {
            var list = CreateList();
            var sut = new ListboxField { LabelText = "Pick", DataContext = list };
            Layout(sut);
            var listbox = Find<ListBox>(sut, "_Listbox");

            AssertThat.AreSame(list.Items[1], listbox.SelectedItem, "Initial selection");

            listbox.SelectedItem = list.Items[0];
            StaThread.DoEvents();

            AssertThat.AreSame(list.Items[0], list.SelectedItem, "View model follows the list box");

            list.SelectByText("Item 3");
            StaThread.DoEvents();

            AssertThat.AreSame(list.Items[2], listbox.SelectedItem, "List box follows the view model");
        });
    }

    [Fact]
    public void ListboxField_WorksWithASelectableCollectionViewModelThatHasNoIsVisible()
    {
        StaThread.Run(() =>
        {
            var items = new SelectableCollectionViewModel<SelectableItem>();
            items.Add(new SelectableItem(false, "A thing"));
            items.Add(new SelectableItem(false, "Another thing"));
            var sut = new ListboxField { DataContext = items };
            Layout(sut);
            var listbox = Find<ListBox>(sut, "_Listbox");

            AssertThat.AreEqual(Visibility.Visible, sut.Visibility,
                "A view model without IsVisible should leave the control visible.");
            AssertThat.AreEqual(2, listbox.Items.Count, "Item count");

            listbox.SelectedItem = items.Items[1];
            StaThread.DoEvents();

            AssertThat.IsTrue(items.Items[1].IsSelected, "Selecting in the list box should select the item.");
        });
    }

    [Fact]
    public void TextboxField_IntFieldWithTextThatIsNotANumber_ShowsTheInputErrorAndKeepsTheValue()
    {
        StaThread.Run(() =>
        {
            var field = new ViewModelField<int>(123);
            var sut = new TextboxField { DataContext = field };
            Layout(sut);
            var textbox = Find<TextBox>(sut, "_Textbox");
            var message = Find<TextBlock>(sut, "_ValidationMessage");

            textbox.Text = "123abc";
            StaThread.DoEvents();

            AssertThat.AreEqual(123, field.Value, "The view model should keep its last good value.");
            AssertThat.AreEqual("123abc", textbox.Text, "The text box should keep what was typed.");
            AssertThat.AreEqual(Visibility.Visible, message.Visibility, "The input error should be visible.");
            AssertThat.AreEqual(field.InputErrorMessage, message.Text, "The input error message");

            textbox.Text = "124";
            StaThread.DoEvents();

            AssertThat.AreEqual(124, field.Value, "View model value");
            AssertThat.AreEqual(Visibility.Collapsed, message.Visibility, "The input error should be gone.");
        });
    }

    [Fact]
    public void TextboxField_WhenTheValueIsSetFromCode_ReplacesTextThatDidNotParse()
    {
        StaThread.Run(() =>
        {
            var field = new ViewModelField<int>(1);
            var sut = new TextboxField { DataContext = field };
            Layout(sut);
            var textbox = Find<TextBox>(sut, "_Textbox");
            textbox.Text = "x";
            StaThread.DoEvents();

            field.Value = 42;
            StaThread.DoEvents();

            AssertThat.AreEqual("42", textbox.Text, "Textbox text");
        });
    }

    [Fact]
    public void FieldControl_ShowsAFailedRule()
    {
        StaThread.Run(() =>
        {
            var field = new ViewModelField<int>(500) { LabelText = "Age" }
                .ValidateRange(1, 120, "{0} must be from 1 to 120.");
            var sut = new TextboxField { DataContext = field };
            Layout(sut);
            var message = Find<TextBlock>(sut, "_ValidationMessage");

            field.Validate();
            StaThread.DoEvents();

            AssertThat.AreEqual(Visibility.Visible, message.Visibility, "The message should be visible.");
            AssertThat.AreEqual("Age must be from 1 to 120.", message.Text, "The message");
        });
    }

    [Fact]
    public void LabelText_ComesFromTheViewModel()
    {
        StaThread.Run(() =>
        {
            var field = new ViewModelField<string>("hello") { LabelText = "First Name" };
            var controls = new FieldControlBase[]
            {
                new TextboxField(), new TextEditorField(), new LabelField(),
                new ComboboxField(), new ListboxField()
            };

            foreach (var sut in controls)
            {
                sut.DataContext = field;
                Layout(sut);

                AssertThat.AreEqual("First Name", Find<TextBlock>(sut, "_Label").Text,
                    $"{sut.GetType().Name} should show the view model's label.");
            }

            field.LabelText = "Given Name";
            StaThread.DoEvents();

            foreach (var sut in controls)
            {
                AssertThat.AreEqual("Given Name", Find<TextBlock>(sut, "_Label").Text,
                    $"{sut.GetType().Name} should follow the view model's label.");
            }
        });
    }

    [Fact]
    public void LabelText_OnTheControl_WinsOverTheViewModel()
    {
        StaThread.Run(() =>
        {
            var field = new ViewModelField<string>("hello") { LabelText = "From the view model" };
            var sut = new TextboxField { LabelText = "From the control", DataContext = field };
            Layout(sut);

            AssertThat.AreEqual("From the control", Find<TextBlock>(sut, "_Label").Text, "Label text");
            AssertThat.AreEqual("From the control", sut.DisplayLabelText, "DisplayLabelText");

            sut.LabelText = string.Empty;
            StaThread.DoEvents();

            AssertThat.AreEqual("From the view model", Find<TextBlock>(sut, "_Label").Text,
                "An empty label on the control should fall back to the view model's label.");
        });
    }

    [Fact]
    public void LabelText_ComesFromAListViewModel()
    {
        StaThread.Run(() =>
        {
            var list = CreateList();
            list.LabelText = "Country";
            var sut = new ComboboxField { DataContext = list };
            Layout(sut);

            AssertThat.AreEqual("Country", Find<TextBlock>(sut, "_Label").Text, "Label text");
        });
    }

    [Fact]
    public void TextboxField_WhenItLosesFocus_ShowsTheValueInTheFieldsFormat()
    {
        StaThread.Run(() =>
        {
            var field = new ViewModelField<int>(1);
            var sut = new TextboxField { DataContext = field };
            Layout(sut);
            var textbox = Find<TextBox>(sut, "_Textbox");

            textbox.Text = "007";
            StaThread.DoEvents();

            AssertThat.AreEqual("007", textbox.Text, "The text should stay as typed while the user is in the field.");

            textbox.RaiseEvent(new RoutedEventArgs(UIElement.LostFocusEvent));
            StaThread.DoEvents();

            AssertThat.AreEqual("7", textbox.Text, "Textbox text after leaving the field");
            AssertThat.AreEqual(7, field.Value, "View model value");
        });
    }
}
