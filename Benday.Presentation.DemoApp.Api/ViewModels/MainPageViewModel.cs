using Benday.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Benday.Presentation.DemoApp.Api.ViewModels;
public class MainPageViewModel : MessagingViewModelBase
{
    public MainPageViewModel(IMessageManager messageManager) : base(messageManager)
    {
        StringField = new ViewModelField<string>(String.Empty);
        IntField = new ViewModelField<int>(123);
        SingleSelectField = new SingleSelectListViewModel(GetSampleItems("Combobox"));
        ListboxSingleSelectField = new SingleSelectListViewModel(GetSampleItems("Single Select Listbox"));
        LabelField = new ViewModelField<string>(String.Empty);
        NotesField = new ViewModelField<string>(
            "This is a multi-line field." + Environment.NewLine +
            "It wraps, scrolls and takes the Enter key.");
        MiscellaneousItems = new SelectableCollectionViewModel<MiscellaneousItem>();

        var items = GetSampleItemsThatAreISelectable("Miscellaneous");

        foreach (var item in items)
        {
            MiscellaneousItems.Items.Add(item);
        }
    }

    public ViewModelField<string> StringField { get; private set; }
    public ViewModelField<string> LabelField { get; private set; }
    public ViewModelField<string> NotesField { get; private set; }
    public ViewModelField<int> IntField { get; private set; }
    public SingleSelectListViewModel SingleSelectField { get; private set; }
    public SingleSelectListViewModel ListboxSingleSelectField { get; private set; }

    private static IList<ISelectableItem> GetSampleItems(
        string controlName)
    {
        var items = new List<ISelectableItem>();

        items.Add(new SelectableItem(false, $"{controlName}: Item 1"));
        items.Add(new SelectableItem(true, $"{controlName}: Item 2"));
        items.Add(new SelectableItem(false, $"{controlName}: Item 3"));
        items.Add(new SelectableItem(false, $"{controlName}: Item 4"));
        items.Add(new SelectableItem(false, $"{controlName}: Item 5"));
        items.Add(new SelectableItem(false, $"{controlName}: Item 6"));
        items.Add(new SelectableItem(false, $"{controlName}: Item 7"));

        return items;
    }

    private static IList<MiscellaneousItem> GetSampleItemsThatAreISelectable(
    string controlName)
    {
        var items = new List<MiscellaneousItem>();

        items.Add(new MiscellaneousItem() { Description = "A thing" });
        items.Add(new MiscellaneousItem() { Description = "Another thing" });
        items.Add(new MiscellaneousItem() { Description = "Yet another thing" });
        items.Add(new MiscellaneousItem() { Description = "One more thing" });
        items.Add(new MiscellaneousItem() { Description = "Stuff" });
        items.Add(new MiscellaneousItem() { Description = "More stuff" });
        items.Add(new MiscellaneousItem() { Description = "Even more stuff" });

        return items;
    }

    public SelectableCollectionViewModel<MiscellaneousItem> MiscellaneousItems { get; private set; }


    private ICommand? _ShowMessageCommand;
    public ICommand ShowMessageCommand
    {
        get
        {
            if (_ShowMessageCommand == null)
            {
                _ShowMessageCommand =
                    new ExceptionHandlingRelayCommand(
                        Messages, () =>
                        {
                            Messages.ShowMessage(
                                $"Hi. It's {DateTime.Now}.",
                                "Current Time");
                        });
            }

            return _ShowMessageCommand;
        }
    }

    private ICommand? _SlowOperationCommand;
    /// <summary>
    /// An async command. While the work is running the command reports that it
    /// cannot execute, so a button bound to it disables itself until it finishes.
    /// </summary>
    public ICommand SlowOperationCommand
    {
        get
        {
            if (_SlowOperationCommand == null)
            {
                _SlowOperationCommand =
                    new ExceptionHandlingAsyncRelayCommand(
                        Messages, RunSlowOperationAsync);
            }

            return _SlowOperationCommand;
        }
    }

    /// <summary>
    /// How long the slow operation pretends to work. Tests set this to zero.
    /// </summary>
    public TimeSpan SlowOperationDuration { get; set; } = TimeSpan.FromSeconds(2);

    private async Task RunSlowOperationAsync()
    {
        await Task.Delay(SlowOperationDuration);

        await Messages.ShowMessage(
            $"The slow operation finished at {DateTime.Now}.",
            "Async Command");
    }

    private ICommand? _ShowErrorMessageCommand;
    public ICommand ShowErrorMessageCommand
    {
        get
        {
            if (_ShowErrorMessageCommand == null)
            {
                _ShowErrorMessageCommand =
                    new ExceptionHandlingRelayCommand(
                        Messages, () =>
                        {
                            throw new InvalidOperationException(
                                "This is an error message.");
                        });
            }

            return _ShowErrorMessageCommand;
        }
    }

    private ICommand? _ShowSummaryCommand;
    public ICommand ShowSummaryCommand
    {
        get
        {
            if (_ShowSummaryCommand == null)
            {
                _ShowSummaryCommand =
                    new ExceptionHandlingRelayCommand(
                        Messages, ShowSummary);
            }

            return _ShowSummaryCommand;
        }
    }

    private ICommand? _ToggleVisibilityCommand;
    public ICommand ToggleVisibilityCommand
    {
        get
        {
            if (_ToggleVisibilityCommand == null)
            {
                _ToggleVisibilityCommand =
                    new ExceptionHandlingRelayCommand(
                        Messages, ToggleVisibility);
            }

            return _ToggleVisibilityCommand;
        }
    }

    private ICommand? _ToggleEnabledCommand;
    public ICommand ToggleEnabledCommand
    {
        get
        {
            if (_ToggleEnabledCommand == null)
            {
                _ToggleEnabledCommand =
                    new ExceptionHandlingRelayCommand(
                        Messages, ToggleEnabled);
            }

            return _ToggleEnabledCommand;
        }
    }

    private ICommand? _ChangeComboboxSelectionCommand;
    public ICommand ChangeComboboxSelectionCommand
    {
        get
        {
            if (_ChangeComboboxSelectionCommand == null)
            {
                _ChangeComboboxSelectionCommand =
                    new ExceptionHandlingRelayCommand(
                        Messages,
                        () => ChangeFieldSelection(SingleSelectField));
            }

            return _ChangeComboboxSelectionCommand;
        }
    }

    private ICommand? _ChangeListboxSelectionCommand;
    public ICommand ChangeListboxSelectionCommand
    {
        get
        {
            if (_ChangeListboxSelectionCommand == null)
            {
                _ChangeListboxSelectionCommand =
                    new ExceptionHandlingRelayCommand(
                        Messages,
                        () => ChangeFieldSelection(ListboxSingleSelectField));
            }

            return _ChangeListboxSelectionCommand;
        }
    }

    private ICommand? _ToggleIsValidCommand;
    public ICommand ToggleIsValidCommand
    {
        get
        {
            if (_ToggleIsValidCommand == null)
            {
                _ToggleIsValidCommand =
                    new ExceptionHandlingRelayCommand(
                        Messages,
                    () => ToggleIsValid());
            }

            return _ToggleIsValidCommand;
        }
    }

    private ICommand? _UpdateLabelFieldCommand;
    public ICommand UpdateLabelFieldCommand
    {
        get
        {
            if (_UpdateLabelFieldCommand == null)
            {
                _UpdateLabelFieldCommand =
                    new ExceptionHandlingRelayCommand(
                        Messages,
                    () => {
                        LabelField.Value = $"Label: {DateTime.Now}";
                    });
            }

            return _UpdateLabelFieldCommand;
        }
    }


    private bool _AreFieldsVisible = true;
    /// <summary>
    /// Whether "Toggle Visibility" has the fields showing.
    /// </summary>
    public bool AreFieldsVisible
    {
        get
        {
            return _AreFieldsVisible;
        }
        private set
        {
            _AreFieldsVisible = value;
            RaisePropertyChanged(nameof(AreFieldsVisible));
            RaisePropertyChanged(nameof(VisibilityStatus));
        }
    }

    private bool _AreFieldsEnabled = true;
    /// <summary>
    /// Whether "Toggle Enabled" has the fields enabled.
    /// </summary>
    public bool AreFieldsEnabled
    {
        get
        {
            return _AreFieldsEnabled;
        }
        private set
        {
            _AreFieldsEnabled = value;
            RaisePropertyChanged(nameof(AreFieldsEnabled));
            RaisePropertyChanged(nameof(EnabledStatus));
        }
    }

    private bool _IsValidationErrorsVisible = false;
    /// <summary>
    /// Whether "Toggle Validation Errors" has the fields marked as invalid.
    /// </summary>
    public bool AreValidationErrorsVisible
    {
        get
        {
            return _IsValidationErrorsVisible;
        }
        private set
        {
            _IsValidationErrorsVisible = value;
            RaisePropertyChanged(nameof(AreValidationErrorsVisible));
            RaisePropertyChanged(nameof(ValidationStatus));
        }
    }

    /// <summary>
    /// The state of the fields as text, for a status display.
    /// </summary>
    public string VisibilityStatus => AreFieldsVisible ? "Visible" : "Hidden";

    public string EnabledStatus => AreFieldsEnabled ? "Enabled" : "Disabled";

    public string ValidationStatus => AreValidationErrorsVisible ? "Errors showing" : "No errors";

    private void ToggleIsValid()
    {
        AreValidationErrorsVisible = !AreValidationErrorsVisible;

        var message = _IsValidationErrorsVisible ?
            "Validation errors are now visible." :
            "Validation errors are now hidden.";

        SingleSelectField.IsValid = !_IsValidationErrorsVisible;
        SingleSelectField.ValidationMessage = message;

        ListboxSingleSelectField.IsValid = !_IsValidationErrorsVisible;
        ListboxSingleSelectField.ValidationMessage = message;

        StringField.IsValid = !_IsValidationErrorsVisible;
        StringField.ValidationMessage = message;

        IntField.IsValid = !_IsValidationErrorsVisible;
        IntField.ValidationMessage = message;

        LabelField.IsValid = !_IsValidationErrorsVisible;
        LabelField.ValidationMessage = message;

        NotesField.IsValid = !_IsValidationErrorsVisible;
        NotesField.ValidationMessage = message;

        MiscellaneousItems.IsValid = !_IsValidationErrorsVisible;
        MiscellaneousItems.ValidationMessage = message;
    }

    private static void ChangeFieldSelection(SingleSelectListViewModel field)
{
    var itemCount = field.Items.Count;

    if (field.SelectedItem == null)
    {
        field.Items[0].IsSelected = true;
    }
    else
    {
        var indexOf = field.Items.IndexOf(field.SelectedItem);

        var newIndex = indexOf + 1;

        if (newIndex >= itemCount)
        {
            newIndex = 0;
        }

        field.Items[newIndex].IsSelected = true;
    }
}


private void ShowSummary()
{
    var builder = new StringBuilder();

    builder.AppendLine("Button clicked.");
    builder.Append("String Field: ");
    builder.AppendLine(StringField.Value);
    builder.Append("Visible: ");
    builder.AppendLine(StringField.IsVisible.ToString());
    builder.Append("Valid: ");
    builder.AppendLine(StringField.IsValid.ToString());

    builder.Append("Int Field: ");
    builder.AppendLine(IntField.Value.ToString());
    builder.Append("Visible: ");
    builder.AppendLine(IntField.IsVisible.ToString());
    builder.Append("Valid: ");
    builder.AppendLine(IntField.IsValid.ToString());

    SummarizeSingleSelect(builder,
                   SingleSelectField,
                              "Combobox Single Select Field");

    SummarizeSingleSelect(builder,
                   ListboxSingleSelectField,
                              "Listbox Single Select Field");

    Messages.ShowMessage(builder.ToString(), "Summary");
}

private static void SummarizeSingleSelect(
    StringBuilder builder, SingleSelectListViewModel viewModel,
    string description)
{
    builder.AppendLine("***");
    builder.Append($"{description}: ");
    if (viewModel.SelectedItem == null)
    {
        builder.AppendLine("(value is null)");
    }
    else
    {
        builder.AppendLine(viewModel.SelectedItem.Text);
    }

    builder.Append("Visible: ");
    builder.AppendLine(viewModel.ToString());
    builder.Append("Valid: ");
    builder.AppendLine(viewModel.IsValid.ToString());

    builder.AppendLine();
}

public void ToggleVisibility()
{
    AreFieldsVisible = !AreFieldsVisible;

    StringField.IsVisible = AreFieldsVisible;
    LabelField.IsVisible = AreFieldsVisible;
    NotesField.IsVisible = AreFieldsVisible;
    IntField.IsVisible = AreFieldsVisible;
    SingleSelectField.IsVisible = AreFieldsVisible;
    ListboxSingleSelectField.IsVisible = AreFieldsVisible;
    MiscellaneousItems.IsVisible = AreFieldsVisible;
}

public void ToggleEnabled()
{
    AreFieldsEnabled = !AreFieldsEnabled;

    StringField.IsEnabled = AreFieldsEnabled;
    LabelField.IsEnabled = AreFieldsEnabled;
    NotesField.IsEnabled = AreFieldsEnabled;
    IntField.IsEnabled = AreFieldsEnabled;
    SingleSelectField.IsEnabled = AreFieldsEnabled;
    ListboxSingleSelectField.IsEnabled = AreFieldsEnabled;
    MiscellaneousItems.IsEnabled = AreFieldsEnabled;
}
}
