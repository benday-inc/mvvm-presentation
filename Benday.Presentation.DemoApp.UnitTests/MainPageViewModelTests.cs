using Benday.Presentation;
using Benday.Presentation.DemoApp.Api.ViewModels;

namespace Benday.ControlsAndViewModelSample.UnitTests;


public class MainPageViewModelTests
{
    private MessageManagerTester _MessageManager;

    public MainPageViewModelTests()
    {
        _MessageManager = new MessageManagerTester();
    }

    [Fact]
    public void ShowMessageCommand_ShouldShowMessage()
    {
        // Arrange
        var viewModel = new MainPageViewModel(_MessageManager);

        // Act
        viewModel.ShowMessageCommand.Execute(null);

        // Assert
        _MessageManager.AssertShowMessageString();
    }

    [Fact]
    public void ShowErrorMessageCommand_ShouldShowMessage()
    {
        // Arrange
        var viewModel = new MainPageViewModel(_MessageManager);

        // Act
        viewModel.ShowErrorMessageCommand.Execute(null);

        // Assert
        _MessageManager.AssertShowMessageException();
    }

    [Fact]
    public void ShowSummaryCommand_ShouldShowSummary()
    {
        // Arrange
        var viewModel = new MainPageViewModel(_MessageManager);

        // Act
        viewModel.ShowSummaryCommand.Execute(null);

        // Assert
        _MessageManager.AssertShowMessageString();
    }

    [Fact]
    public void ToggleVisibilityCommand_ShouldToggleVisibility()
    {
        // Arrange
        var viewModel = new MainPageViewModel(_MessageManager);

        // get the original isvisible values
        var originalStringFieldIsVisible = viewModel.StringField.IsVisible;
        var originalLabelFieldIsVisible = viewModel.LabelField.IsVisible;
        var originalIntFieldIsVisible = viewModel.IntField.IsVisible;
        var originalSingleSelectFieldIsVisible = viewModel.SingleSelectField.IsVisible;
        var originalListboxSingleSelectFieldIsVisible =
            viewModel.ListboxSingleSelectField.IsVisible;

        // Act
        viewModel.ToggleVisibilityCommand.Execute(null);

        // Assert

        // check that the values have been toggled
        Assert.NotEqual(originalStringFieldIsVisible, viewModel.StringField.IsVisible);
        Assert.NotEqual(originalLabelFieldIsVisible, viewModel.LabelField.IsVisible);
        Assert.NotEqual(originalIntFieldIsVisible, viewModel.IntField.IsVisible);
        Assert.NotEqual(originalSingleSelectFieldIsVisible, viewModel.SingleSelectField.IsVisible);
        Assert.NotEqual(originalListboxSingleSelectFieldIsVisible,
            viewModel.ListboxSingleSelectField.IsVisible);
    }

    [Fact]
    public void ToggleVisibilityCommand_ShouldUpdateTheStatus()
    {
        var viewModel = new MainPageViewModel(_MessageManager);

        AssertThat.AreEqual("Visible", viewModel.VisibilityStatus, "The fields should start visible.");

        viewModel.ToggleVisibilityCommand.Execute(null);

        AssertThat.IsFalse(viewModel.AreFieldsVisible, "The fields should be hidden.");
        AssertThat.IsFalse(viewModel.MiscellaneousItems.IsVisible, "The miscellaneous items should be hidden.");
        AssertThat.AreEqual("Hidden", viewModel.VisibilityStatus, "Wrong visibility status.");
    }

    [Fact]
    public void ToggleEnabledCommand_ShouldDisableEveryFieldAndUpdateTheStatus()
    {
        var viewModel = new MainPageViewModel(_MessageManager);

        AssertThat.AreEqual("Enabled", viewModel.EnabledStatus, "The fields should start enabled.");

        viewModel.ToggleEnabledCommand.Execute(null);

        AssertThat.IsFalse(viewModel.AreFieldsEnabled, "The fields should be disabled.");
        AssertThat.AreEqual("Disabled", viewModel.EnabledStatus, "Wrong enabled status.");
        AssertThat.IsFalse(viewModel.StringField.IsEnabled, "The string field should be disabled.");
        AssertThat.IsFalse(viewModel.ListboxSingleSelectField.IsEnabled, "The listbox should be disabled.");
        AssertThat.IsFalse(viewModel.MiscellaneousItems.IsEnabled, "The miscellaneous items should be disabled.");
    }

    [Fact]
    public void ToggleIsValidCommand_ShouldUpdateTheStatus()
    {
        var viewModel = new MainPageViewModel(_MessageManager);

        AssertThat.AreEqual("No errors", viewModel.ValidationStatus, "The fields should start valid.");

        viewModel.ToggleIsValidCommand.Execute(null);

        AssertThat.IsTrue(viewModel.AreValidationErrorsVisible, "The validation errors should be showing.");
        AssertThat.AreEqual("Errors showing", viewModel.ValidationStatus, "Wrong validation status.");
    }

    [Fact]
    public void MiscellaneousItems_Select_IsSelected_Assignment()
    {
        // Arrange
        var viewModel = new MainPageViewModel(_MessageManager);

        AssertThat.AreNotEqual(0, viewModel.MiscellaneousItems.Items.Count, "The demo should have miscellaneous items.");

        var itemCount = viewModel.MiscellaneousItems.Items.Count;

        // Act & assert

        for (int i = 0; i < itemCount; i++)
        {
            var item = viewModel.MiscellaneousItems.Items[i];
            AssertThat.IsFalse(item.IsSelected, $"Item {i} should not be selected yet.");

            item.IsSelected = true;

            AssertThat.IsTrue(item.IsSelected, $"Item {i} should be selected.");
        }
    }

    [Fact]
    public void MiscellaneousItems_Select_SelectedItem_Assignment()
    {
        // Arrange
        var viewModel = new MainPageViewModel(_MessageManager);

        AssertThat.AreNotEqual(0, viewModel.MiscellaneousItems.Items.Count, "The demo should have miscellaneous items.");

        var itemCount = viewModel.MiscellaneousItems.Items.Count;

        // Act & assert

        for (int i = 0; i < itemCount; i++)
        {
            var item = viewModel.MiscellaneousItems.Items[i];
            AssertThat.IsFalse(item.IsSelected, $"Item {i} should not be selected yet.");

            viewModel.MiscellaneousItems.SelectedItem = item;

            AssertThat.IsTrue(item.IsSelected, $"Item {i} should be selected.");
        }
    }

    [Fact]
    public void ToggleVisibilityCommand_ShouldToggleVisibilityBackWhenCalledTwice()
    {
        // Arrange
        var viewModel = new MainPageViewModel(_MessageManager);

        // get the original isvisible values
        var originalStringFieldIsVisible = viewModel.StringField.IsVisible;
        var originalLabelFieldIsVisible = viewModel.LabelField.IsVisible;
        var originalIntFieldIsVisible = viewModel.IntField.IsVisible;
        var originalSingleSelectFieldIsVisible = viewModel.SingleSelectField.IsVisible;
        var originalListboxSingleSelectFieldIsVisible =
            viewModel.ListboxSingleSelectField.IsVisible;

        // Act
        viewModel.ToggleVisibilityCommand.Execute(null);
        viewModel.ToggleVisibilityCommand.Execute(null);

        // Assert

        // check that the values have been toggled
        Assert.Equal(originalStringFieldIsVisible, viewModel.StringField.IsVisible);
        Assert.Equal(originalLabelFieldIsVisible, viewModel.LabelField.IsVisible);
        Assert.Equal(originalIntFieldIsVisible, viewModel.IntField.IsVisible);
        Assert.Equal(originalSingleSelectFieldIsVisible, viewModel.SingleSelectField.IsVisible);
        Assert.Equal(originalListboxSingleSelectFieldIsVisible,
            viewModel.ListboxSingleSelectField.IsVisible);
    }

    [Fact]
    public void ToggleEnabledCommand_ShouldToggleEnabled()
    {
        // Arrange
        var viewModel = new MainPageViewModel(_MessageManager);

        // get the original isEnabled values
        var originalStringFieldIsEnabled = viewModel.StringField.IsEnabled;
        var originalLabelFieldIsEnabled = viewModel.LabelField.IsEnabled;
        var originalIntFieldIsEnabled = viewModel.IntField.IsEnabled;
        var originalSingleSelectFieldIsEnabled = viewModel.SingleSelectField.IsEnabled;
        var originalListboxSingleSelectFieldIsEnabled =
            viewModel.ListboxSingleSelectField.IsEnabled;

        // Act
        viewModel.ToggleEnabledCommand.Execute(null);

        // Assert

        // check that the values have been toggled
        Assert.NotEqual(originalStringFieldIsEnabled, viewModel.StringField.IsEnabled);
        Assert.NotEqual(originalLabelFieldIsEnabled, viewModel.LabelField.IsEnabled);
        Assert.NotEqual(originalIntFieldIsEnabled, viewModel.IntField.IsEnabled);
        Assert.NotEqual(originalSingleSelectFieldIsEnabled, viewModel.SingleSelectField.IsEnabled);
        Assert.NotEqual(originalListboxSingleSelectFieldIsEnabled,
            viewModel.ListboxSingleSelectField.IsEnabled);
    }

    [Fact]
    public void ToggleEnabledCommand_ShouldToggleEnabledBackWhenCalledTwice()
    {
        // Arrange
        var viewModel = new MainPageViewModel(_MessageManager);

        // get the original isEnabled values
        var originalStringFieldIsEnabled = viewModel.StringField.IsEnabled;
        var originalLabelFieldIsEnabled = viewModel.LabelField.IsEnabled;
        var originalIntFieldIsEnabled = viewModel.IntField.IsEnabled;
        var originalSingleSelectFieldIsEnabled = viewModel.SingleSelectField.IsEnabled;
        var originalListboxSingleSelectFieldIsEnabled =
            viewModel.ListboxSingleSelectField.IsEnabled;

        // Act
        viewModel.ToggleEnabledCommand.Execute(null);
        viewModel.ToggleEnabledCommand.Execute(null);

        // Assert

        // check that the values have been toggled
        Assert.Equal(originalStringFieldIsEnabled, viewModel.StringField.IsEnabled);
        Assert.Equal(originalLabelFieldIsEnabled, viewModel.LabelField.IsEnabled);
        Assert.Equal(originalIntFieldIsEnabled, viewModel.IntField.IsEnabled);
        Assert.Equal(originalSingleSelectFieldIsEnabled, viewModel.SingleSelectField.IsEnabled);
        Assert.Equal(originalListboxSingleSelectFieldIsEnabled,
            viewModel.ListboxSingleSelectField.IsEnabled);
    }

    [Fact]
    public async Task SlowOperationCommand_ShouldShowMessageWhenTheWorkFinishes()
    {
        // Arrange
        var viewModel = new MainPageViewModel(_MessageManager);
        viewModel.SlowOperationDuration = TimeSpan.Zero;
        var command = viewModel.SlowOperationCommand.ShouldBeOfType<ExceptionHandlingAsyncRelayCommand>(
            "SlowOperationCommand should be the async command.");

        // Act
        await command.ExecuteAsync(null);

        // Assert
        _MessageManager.AssertShowMessageString();
    }

    [Fact]
    public void ToggleVisibilityCommand_ShouldToggleTheNotesField()
    {
        // Arrange
        var viewModel = new MainPageViewModel(_MessageManager);

        // Act
        viewModel.ToggleVisibilityCommand.Execute(null);

        // Assert
        AssertThat.IsFalse(viewModel.NotesField.IsVisible, "NotesField should be hidden with the other fields.");
    }

    [Fact]
    public void IntField_TextThatIsNotANumber_IsAnInputErrorAndKeepsTheValue()
    {
        var viewModel = new MainPageViewModel(_MessageManager);

        viewModel.IntField.Text = "123abc";

        Assert.Equal(123, viewModel.IntField.Value);
        Assert.True(viewModel.IntField.HasInputError);
        Assert.False(viewModel.IntField.IsValid);
    }

    [Fact]
    public void IntField_ValueOutOfRange_IsInvalidUntilItIsBackInRange()
    {
        var viewModel = new MainPageViewModel(_MessageManager);

        viewModel.IntField.Text = "5000";

        Assert.Equal(5000, viewModel.IntField.Value);
        Assert.False(viewModel.IntField.IsValid);
        Assert.Equal("Enter a value from 0 to 1000.", viewModel.IntField.ValidationMessage);

        viewModel.IntField.Text = "500";

        Assert.True(viewModel.IntField.IsValid);
    }

    [Fact]
    public void AmountField_HasItsLabelAndARangeRule()
    {
        var viewModel = new MainPageViewModel(_MessageManager);

        Assert.Equal("Amount Field ($0.01 to $500)", viewModel.AmountField.LabelText);

        viewModel.AmountField.Value = 0m;

        Assert.False(viewModel.AmountField.IsValid);
        Assert.Equal("Enter an amount from $0.01 to $500.", viewModel.AmountField.ValidationMessage);
    }

    [Fact]
    public void AmountField_IsACurrencyFieldThatRejectsThreeDecimalPlaces()
    {
        var before = System.Globalization.CultureInfo.CurrentCulture;
        System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo("en-US");

        try
        {
            var viewModel = new MainPageViewModel(_MessageManager);

            Assert.Equal("$19.99", viewModel.AmountField.Text);

            viewModel.AmountField.Text = "119.991";

            Assert.True(viewModel.AmountField.HasInputError);
            Assert.Equal(19.99m, viewModel.AmountField.Value);

            viewModel.AmountField.Text = "25.5";
            viewModel.AmountField.FormatText();

            Assert.Equal(25.5m, viewModel.AmountField.Value);
            Assert.Equal("$25.50", viewModel.AmountField.Text);
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentCulture = before;
        }
    }

    [Fact]
    public void NumberDateAndTimeFields_ParseTextAndReportBadText()
    {
        var before = System.Globalization.CultureInfo.CurrentCulture;
        System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo("en-US");

        try
        {
            var viewModel = new MainPageViewModel(_MessageManager);

            viewModel.DoubleField.Text = "101.25";
            viewModel.DateTimeField.Text = "2/3/2027 4:05 PM";
            viewModel.DateField.Text = "2/3/2027";
            viewModel.TimeField.Text = "4:05 PM";

            Assert.Equal(101.25, viewModel.DoubleField.Value);
            Assert.Equal(new DateTime(2027, 2, 3, 16, 5, 0), viewModel.DateTimeField.Value);
            Assert.Equal(new DateOnly(2027, 2, 3), viewModel.DateField.Value);
            Assert.Equal(new TimeOnly(16, 5), viewModel.TimeField.Value);

            viewModel.DateField.Text = "not a date";

            Assert.True(viewModel.DateField.HasInputError);
            Assert.Equal(new DateOnly(2027, 2, 3), viewModel.DateField.Value);
            Assert.Equal("Date Field (in 2027)", viewModel.DateField.LabelText);

            viewModel.DateField.Text = "2/3/2028";

            Assert.False(viewModel.DateField.IsValid);
            Assert.Equal("Enter a date in 2027.", viewModel.DateField.ValidationMessage);

            viewModel.DoubleField.Text = "250";

            Assert.Equal("Double Field must be from 0 to 200.", viewModel.DoubleField.ValidationMessage);
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentCulture = before;
        }
    }

    [Fact]
    public void ShowSummaryCommand_ShowsWhetherEachFieldAndListIsVisible()
    {
        var viewModel = new MainPageViewModel(_MessageManager);

        viewModel.ShowSummaryCommand.Execute(null);

        var summary = _MessageManager.ShowMessageStringStringMessageArgument ?? string.Empty;

        // three fields and the two lists
        Assert.Equal(5, CountOf(summary, "Visible: True"));
        Assert.DoesNotContain("ViewModel", summary);

        viewModel.ToggleVisibilityCommand.Execute(null);
        viewModel.ShowSummaryCommand.Execute(null);

        summary = _MessageManager.ShowMessageStringStringMessageArgument ?? string.Empty;

        Assert.Equal(5, CountOf(summary, "Visible: False"));
        Assert.Equal(0, CountOf(summary, "Visible: True"));
    }

    private static int CountOf(string text, string value)
    {
        return text.Split(value).Length - 1;
    }
}
