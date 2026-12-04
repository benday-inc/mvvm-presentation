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
}
