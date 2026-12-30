using Benday.Presentation.Controls;

namespace Benday.Presentation.Maui.UnitTests;

/// <summary>
/// What every field control gets from <see cref="FieldControlBase"/>: the label text,
/// following the view model's IsVisible, and the named parts.
/// </summary>
public class FieldControlBaseFixture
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
    public void EveryFieldControl_DerivesFromFieldControlBase()
    {
        MauiTestApplication.Create();

        var controlTypes = typeof(FieldControlBase).Assembly.GetTypes()
            .Where(type => type.Name.EndsWith("Field") && type.IsClass && type.IsPublic)
            .ToList();

        AssertThat.AreEqual(5, controlTypes.Count, "Wrong number of field controls.");

        foreach (var type in controlTypes)
        {
            AssertThat.IsTrue(typeof(FieldControlBase).IsAssignableFrom(type),
                $"{type.Name} should derive from FieldControlBase.");
        }
    }

    [Fact]
    public void LabelText_WhenSet_ShowsOnTheLabel()
    {
        MauiTestApplication.Create();

        foreach (var control in CreateEveryFieldControl())
        {
            control.LabelText = "First Name";

            AssertThat.AreEqual("First Name", control.LabelText,
                $"{control.GetType().Name} should return its label text.");
            AssertThat.AreEqual("First Name", control.FindByName<Label>("_Label").Text,
                $"{control.GetType().Name} should show its label text.");
        }
    }

    [Fact]
    public void LabelText_WhenSetToNull_IsEmpty()
    {
        MauiTestApplication.Create();

        foreach (var control in CreateEveryFieldControl())
        {
            control.LabelText = "First Name";

            control.SetLabelText(null!);

            AssertThat.AreEqual(string.Empty, control.LabelText,
                $"{control.GetType().Name} should have an empty label text.");
            AssertThat.AreEqual(string.Empty, control.FindByName<Label>("_Label").Text,
                $"{control.GetType().Name} should show an empty label.");
        }
    }

    [Fact]
    public void IsVisible_FollowsTheViewModel()
    {
        MauiTestApplication.Create();

        foreach (var control in CreateEveryFieldControl())
        {
            var field = new ViewModelField<string>("value");
            control.BindingContext = field;

            AssertThat.IsTrue(control.IsVisible, $"{control.GetType().Name} should start visible.");

            field.IsVisible = false;

            AssertThat.IsFalse(control.IsVisible, $"{control.GetType().Name} should be hidden.");

            field.IsVisible = true;

            AssertThat.IsTrue(control.IsVisible, $"{control.GetType().Name} should be visible again.");
        }
    }

    [Fact]
    public void IsVisible_WhenTheViewModelHasNoIsVisible_StaysVisible()
    {
        MauiTestApplication.Create();

        foreach (var control in CreateEveryFieldControl())
        {
            control.BindingContext = new ViewModelWithoutIsVisible();

            AssertThat.IsTrue(control.IsVisible,
                $"{control.GetType().Name} should stay visible when the view model has no IsVisible.");
        }
    }

    [Fact]
    public void IsVisible_WithNoViewModel_IsVisible()
    {
        MauiTestApplication.Create();

        foreach (var control in CreateEveryFieldControl())
        {
            AssertThat.IsTrue(control.IsVisible,
                $"{control.GetType().Name} should be visible before it has a view model.");
        }
    }

    [Fact]
    public void ValidationMessage_FollowsTheViewModel()
    {
        MauiTestApplication.Create();

        foreach (var control in CreateEveryFieldControl())
        {
            var field = new ViewModelField<string>("value");
            control.BindingContext = field;
            var message = control.FindByName<Label>("_ValidationMessage");

            AssertThat.IsNotNull(message, $"{control.GetType().Name} should have a part named _ValidationMessage.");
            AssertThat.IsFalse(message.IsVisible, $"{control.GetType().Name} should not show a message for a valid field.");

            field.ValidationMessage = "Not good.";
            field.IsValid = false;

            AssertThat.IsTrue(message.IsVisible, $"{control.GetType().Name} should show the message for an invalid field.");
            AssertThat.AreEqual("Not good.", message.Text, $"{control.GetType().Name} shows the wrong message.");
        }
    }

    private class ViewModelWithoutIsVisible
    {
        public string Value { get; set; } = "value";
    }
}
