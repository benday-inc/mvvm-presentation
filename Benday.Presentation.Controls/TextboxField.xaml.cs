namespace Benday.Presentation.Controls;

/// <summary>
/// A control that contains a label and a textbox. This typically is bound to an instance of
/// ViewModelField.
/// </summary>
public partial class TextboxField : FieldControlBase
{
    public TextboxField()
    {
        InitializeComponent();

        _Textbox.Unfocused += OnTextboxUnfocused;
    }

    // When the user leaves the text box the field shows its value in its own format:
    // "007" becomes "7", and a currency field shows "$19.50" for "19.5".
    private void OnTextboxUnfocused(object? sender, FocusEventArgs e)
    {
        (BindingContext as ITextField)?.FormatText();
    }
}
