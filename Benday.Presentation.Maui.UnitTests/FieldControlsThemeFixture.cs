using Benday.Presentation.Controls;

namespace Benday.Presentation.Maui.UnitTests;

/// <summary>
/// The field controls in an application that set nothing up: no merged dictionaries, no
/// converters in App.xaml.
/// </summary>
public class FieldControlsThemeFixture
{
    private static readonly Color LightMuted = Color.FromArgb("#6B665E");
    private static readonly Color DarkMuted = Color.FromArgb("#9DAABC");
    private static readonly Color LightText = Color.FromArgb("#16233A");
    private static readonly Color DarkText = Color.FromArgb("#FFFFFF");
    private static readonly Color LightField = Color.FromArgb("#FFFFFF");
    private static readonly Color DarkField = Color.FromArgb("#1D2B44");

    private static T Show<T>(T control) where T : ContentView
    {
        // a control picks up the application's resources once it is in a page
        var page = new ContentPage { Content = control };

        page.Parent = Application.Current;

        return control;
    }

    [Fact]
    public void EveryControl_CanBeCreatedWithNoSetup()
    {
        MauiTestApplication.Create();

        Show(new TextboxField { LabelText = "Text" }).BindingContext = new ViewModelField<string>("value");
        Show(new TextEditorField { LabelText = "Editor" }).BindingContext = new ViewModelField<string>("value");
        Show(new LabelField { LabelText = "Label" }).BindingContext = new ViewModelField<string>("value");
        Show(new ComboboxField { LabelText = "Combobox" }).BindingContext =
            new SingleSelectListViewModel(new[] { new SelectableItem(true, "One") });
        Show(new ListboxField { LabelText = "Listbox" }).BindingContext =
            new SingleSelectListViewModel(new[] { new SelectableItem(true, "One") });

        AssertThat.IsTrue(Application.Current!.Resources.TryGetValue("FieldLabelStyle", out _),
            "Creating a control should have loaded the field styles.");
    }

    [Fact]
    public void TextboxField_FollowsTheTheme()
    {
        MauiTestApplication.Create();

        var control = Show(new TextboxField { LabelText = "Text" });
        var label = control.FindByName<Label>("_Label");
        var textbox = control.FindByName<Entry>("_Textbox");

        AssertThat.AreEqual(LightMuted, label.TextColor, "Wrong label color in the light theme.");
        AssertThat.AreEqual(LightText, textbox.TextColor, "Wrong text color in the light theme.");
        AssertThat.AreEqual(LightField, textbox.BackgroundColor, "Wrong field color in the light theme.");
        AssertThat.AreEqual(44d, textbox.MinimumHeightRequest, "Wrong field height.");

        BendayTheme.Apply(BendayTheme.Dark);

        AssertThat.AreEqual(DarkMuted, label.TextColor, "Wrong label color in the dark theme.");
        AssertThat.AreEqual(DarkText, textbox.TextColor, "Wrong text color in the dark theme.");
        AssertThat.AreEqual(DarkField, textbox.BackgroundColor, "Wrong field color in the dark theme.");
    }

    [Fact]
    public void TextEditorField_FollowsTheTheme()
    {
        MauiTestApplication.Create();

        var textbox = Show(new TextEditorField()).FindByName<Editor>("_Textbox");

        AssertThat.AreEqual(LightText, textbox.TextColor, "Wrong text color in the light theme.");
        AssertThat.AreEqual(100d, textbox.MinimumHeightRequest, "Wrong minimum height.");

        BendayTheme.Apply(BendayTheme.Dark);

        AssertThat.AreEqual(DarkText, textbox.TextColor, "Wrong text color in the dark theme.");
    }

    [Fact]
    public void ComboboxField_FollowsTheTheme()
    {
        MauiTestApplication.Create();

        var combobox = Show(new ComboboxField()).FindByName<Picker>("_Combobox");

        AssertThat.AreEqual(LightText, combobox.TextColor, "Wrong text color in the light theme.");

        BendayTheme.Apply(BendayTheme.Dark);

        AssertThat.AreEqual(DarkText, combobox.TextColor, "Wrong text color in the dark theme.");
        AssertThat.AreEqual(DarkField, combobox.BackgroundColor, "Wrong field color in the dark theme.");
    }

    [Fact]
    public void ListboxField_FollowsTheTheme()
    {
        MauiTestApplication.Create();

        var control = Show(new ListboxField());
        control.BindingContext = new SingleSelectListViewModel(new[] { new SelectableItem(true, "One") });
        var row = ListboxRow(control, 0);
        var text = row.Children.OfType<Label>().Single();
        var selection = SelectionOf(row);

        AssertThat.AreEqual("One", text.Text, "The row should show the item's text.");
        AssertThat.AreEqual(LightText, text.TextColor, "Wrong row text color in the light theme.");
        AssertThat.AreEqual(LightField, row.BackgroundColor, "Wrong row color in the light theme.");
        AssertThat.AreEqual(Color.FromArgb("#D8D5D0"), selection.Color, "Wrong selection color in the light theme.");

        BendayTheme.Apply(BendayTheme.Dark);

        AssertThat.AreEqual(DarkText, text.TextColor, "Wrong row text color in the dark theme.");
        AssertThat.AreEqual(DarkField, row.BackgroundColor, "Wrong row color in the dark theme.");
        AssertThat.AreEqual(Color.FromArgb("#2C3F62"), selection.Color, "Wrong selection color in the dark theme.");
    }

    [Fact]
    public void ListboxField_RowFollowsTheSelection()
    {
        MauiTestApplication.Create();

        var first = new SelectableItem(true, "One");
        var second = new SelectableItem(false, "Two");
        var control = Show(new ListboxField());
        control.BindingContext = new SingleSelectListViewModel(new[] { first, second });
        var firstSelection = SelectionOf(ListboxRow(control, 0));
        var secondSelection = SelectionOf(ListboxRow(control, 1));

        AssertThat.IsTrue(firstSelection.IsVisible, "The first row should look selected.");
        AssertThat.IsFalse(secondSelection.IsVisible, "The second row should not look selected.");

        second.IsSelected = true;

        AssertThat.IsFalse(firstSelection.IsVisible, "The first row should no longer look selected.");
        AssertThat.IsTrue(secondSelection.IsVisible, "The second row should look selected.");
    }

    [Fact]
    public void ListboxField_IsDimmedWhenDisabled()
    {
        MauiTestApplication.Create();

        var field = new SingleSelectListViewModel(new[] { new SelectableItem(true, "One") });
        var control = Show(new ListboxField());
        control.BindingContext = field;
        var listbox = control.FindByName<CollectionView>("_Listbox");

        AssertThat.AreEqual(1d, listbox.Opacity, "An enabled list should not be dimmed.");

        field.IsEnabled = false;

        AssertThat.IsFalse(listbox.IsEnabled, "The list should be disabled.");
        AssertThat.AreEqual(0.5d, listbox.Opacity, "A disabled list should be dimmed.");

        field.IsEnabled = true;

        AssertThat.AreEqual(1d, listbox.Opacity, "The list should not stay dimmed.");
    }

    [Fact]
    public void DisabledField_KeepsItsColorsAndIsDimmed()
    {
        MauiTestApplication.Create();

        var field = new ViewModelField<string>("value") { IsEnabled = false };
        var control = Show(new TextboxField());
        control.BindingContext = field;
        var label = control.FindByName<Label>("_Label");
        var textbox = control.FindByName<Entry>("_Textbox");

        AssertThat.AreEqual(1d, label.Opacity, "A disabled field's label should not be dimmed.");
        AssertThat.AreEqual(0.5d, textbox.Opacity, "A disabled field should be dimmed.");
        AssertThat.AreEqual(LightText, textbox.TextColor, "A disabled field should keep its text color in the light theme.");
        AssertThat.AreEqual(LightField, textbox.BackgroundColor, "A disabled field should keep its field color in the light theme.");

        BendayTheme.Apply(BendayTheme.Dark);

        AssertThat.AreEqual(DarkMuted, label.TextColor, "A disabled field's label should follow the theme.");
        AssertThat.AreEqual(DarkText, textbox.TextColor, "A disabled field should follow the theme's text color.");
        AssertThat.AreEqual(DarkField, textbox.BackgroundColor, "A disabled field should follow the theme's field color.");
    }

    [Fact]
    public void FieldThatWasDisabled_StillFollowsTheTheme()
    {
        MauiTestApplication.Create();

        var field = new ViewModelField<string>("value") { IsEnabled = false };
        var control = Show(new TextboxField());
        control.BindingContext = field;
        var textbox = control.FindByName<Entry>("_Textbox");

        field.IsEnabled = true;

        AssertThat.AreEqual(1d, textbox.Opacity, "The field should not stay dimmed.");

        BendayTheme.Apply(BendayTheme.Dark);

        AssertThat.AreEqual(DarkText, textbox.TextColor, "A field that was disabled should follow the theme's text color.");
        AssertThat.AreEqual(DarkField, textbox.BackgroundColor, "A field that was disabled should follow the theme's field color.");
    }

    [Fact]
    public void DisabledField_IgnoresTheDisabledColorsOfTheApplicationsOwnStyles()
    {
        // the MAUI project template's implicit styles gray out disabled text
        var application = MauiTestApplication.Create();
        application.Resources.Add(ImplicitStyleWithDisabledTextColor<Label>(Label.TextColorProperty));
        application.Resources.Add(ImplicitStyleWithDisabledTextColor<Entry>(Entry.TextColorProperty));
        application.Resources.Add(ImplicitStyleWithDisabledTextColor<Editor>(Editor.TextColorProperty));
        application.Resources.Add(ImplicitStyleWithDisabledTextColor<Picker>(Picker.TextColorProperty));
        BendayTheme.Apply(BendayTheme.Dark);

        var disabled = new ViewModelField<string>("value") { IsEnabled = false };
        var textbox = Show(new TextboxField());
        textbox.BindingContext = disabled;
        var editor = Show(new TextEditorField());
        editor.BindingContext = disabled;
        var labelField = Show(new LabelField());
        labelField.BindingContext = disabled;
        var combobox = Show(new ComboboxField());
        combobox.BindingContext =
            new SingleSelectListViewModel(new[] { new SelectableItem(true, "One") }) { IsEnabled = false };
        var listbox = Show(new ListboxField());
        listbox.BindingContext =
            new SingleSelectListViewModel(new[] { new SelectableItem(true, "One") }) { IsEnabled = false };
        var rowText = ListboxRow(listbox, 0).Children.OfType<Label>().Single();

        AssertThat.AreEqual(DarkMuted, textbox.FindByName<Label>("_Label").TextColor, "Wrong label color on a disabled field.");
        AssertThat.AreEqual(DarkText, textbox.FindByName<Entry>("_Textbox").TextColor, "Wrong text color in a disabled textbox.");
        AssertThat.AreEqual(DarkText, editor.FindByName<Editor>("_Textbox").TextColor, "Wrong text color in a disabled editor.");
        AssertThat.AreEqual(DarkText, labelField.FindByName<Label>("_Value").TextColor, "Wrong text color in a disabled label field.");
        AssertThat.AreEqual(DarkText, combobox.FindByName<Picker>("_Combobox").TextColor, "Wrong text color in a disabled combobox.");
        AssertThat.IsFalse(rowText.IsEnabled, "The row of a disabled list should be disabled.");
        AssertThat.AreEqual(DarkText, rowText.TextColor, "A disabled list is dimmed; its row text keeps its color.");
    }

    private static Style ImplicitStyleWithDisabledTextColor<T>(BindableProperty textColor)
    {
        var disabled = new VisualState { Name = "Disabled" };
        disabled.Setters.Add(new Setter { Property = textColor, Value = Colors.DimGray });

        var states = new VisualStateGroup { Name = "CommonStates" };
        states.States.Add(new VisualState { Name = "Normal" });
        states.States.Add(disabled);

        var style = new Style(typeof(T));
        style.Setters.Add(new Setter
        {
            Property = VisualStateManager.VisualStateGroupsProperty,
            Value = new VisualStateGroupList { states }
        });

        return style;
    }

    [Fact]
    public void ListboxField_RowThatWasSelectedStillFollowsTheTheme()
    {
        MauiTestApplication.Create();

        var first = new SelectableItem(true, "One");
        var second = new SelectableItem(false, "Two");
        var control = Show(new ListboxField());
        control.BindingContext = new SingleSelectListViewModel(new[] { first, second });
        var row = ListboxRow(control, 0);

        BendayTheme.Apply(BendayTheme.Dark);
        second.IsSelected = true;

        AssertThat.AreEqual(DarkField, row.BackgroundColor, "A row that is no longer selected should have the dark row color.");
    }

    private static BoxView SelectionOf(Grid row)
    {
        // the first BoxView is the selection, the second is the line under the row
        return row.Children.OfType<BoxView>().First();
    }

    private static Grid ListboxRow(ListboxField control, int index)
    {
        var listbox = control.FindByName<CollectionView>("_Listbox");

        // there is no platform here to make the rows, so make one the way the platform would
        var row = (Grid)listbox.ItemTemplate.CreateContent();
        row.BindingContext = listbox.ItemsSource.Cast<object>().ElementAt(index);
        row.Parent = listbox;

        return row;
    }

    [Fact]
    public void LabelField_FollowsTheTheme()
    {
        MauiTestApplication.Create();

        var value = Show(new LabelField()).FindByName<Label>("_Value");

        AssertThat.AreEqual(LightText, value.TextColor, "Wrong text color in the light theme.");

        BendayTheme.Apply(BendayTheme.Dark);

        AssertThat.AreEqual(DarkText, value.TextColor, "Wrong text color in the dark theme.");
    }

    [Fact]
    public void LabelText_SetAsItIsFromXaml_ShowsOnEveryControl()
    {
        MauiTestApplication.Create();

        // XAML sets the bindable property and does not go through the LabelText setter
        var controls = new (FieldControlBase Control, BindableProperty Property)[]
        {
            (new TextboxField(), TextboxField.LabelTextProperty),
            (new TextEditorField(), TextEditorField.LabelTextProperty),
            (new ComboboxField(), ComboboxField.LabelTextProperty),
            (new ListboxField(), ListboxField.LabelTextProperty),
            (new LabelField(), LabelField.LabelTextProperty)
        };

        foreach (var (control, property) in controls)
        {
            control.SetValue(property, "First Name");

            AssertThat.AreEqual("First Name", control.FindByName<Label>("_Label").Text,
                $"{control.GetType().Name} should show its label text.");
        }
    }

    [Fact]
    public void ValidationMessage_ShowsOnlyWhenTheFieldIsInvalid()
    {
        MauiTestApplication.Create();

        var field = new ViewModelField<string>("value");
        var control = Show(new TextboxField());
        control.BindingContext = field;

        var message = ((Grid)control.Content).Children.OfType<Label>().Single(x => x != control.FindByName<Label>("_Label"));

        AssertThat.IsFalse(message.IsVisible, "A valid field should not show a validation message.");

        field.ValidationMessage = "Required";
        field.IsValid = false;

        AssertThat.IsTrue(message.IsVisible, "An invalid field should show its validation message.");
        AssertThat.AreEqual("Required", message.Text, "Wrong validation message.");
        AssertThat.AreEqual(Color.FromArgb("#B3261E"), message.TextColor, "Wrong color for the message.");
    }

    [Fact]
    public void ApplicationStyle_ReplacesTheBuiltInOne()
    {
        var application = MauiTestApplication.Create();
        var own = new Style(typeof(Label));
        own.Setters.Add(new Setter { Property = Label.TextColorProperty, Value = Colors.Purple });
        application.Resources["FieldLabelStyle"] = own;

        var label = Show(new TextboxField()).FindByName<Label>("_Label");

        AssertThat.AreEqual(Colors.Purple, label.TextColor, "The application's style should be used.");
    }

    [Fact]
    public void AppXamlFromVersion3_StillWorks()
    {
        // LegacyApp.xaml merges Styles/Styles.xaml and declares the converters itself,
        // which is what an app had to do before 4.0
        DispatcherProviderForLegacyApp();
        var application = new LegacyApp();
        Application.Current = application;
        application.UserAppTheme = AppTheme.Light;
        BendayTheme.Apply(BendayTheme.System);

        var control = Show(new TextboxField());
        var label = control.FindByName<Label>("_Label");

        AssertThat.AreEqual(LightMuted, label.TextColor, "The control should be themed.");

        BendayTheme.Apply(BendayTheme.Dark);

        AssertThat.AreEqual(DarkMuted, label.TextColor, "The control should follow the theme.");
    }

    private static void DispatcherProviderForLegacyApp()
    {
        Microsoft.Maui.Dispatching.DispatcherProvider.SetCurrent(
            new MauiTestApplication.ImmediateDispatcherProvider());
    }
}
