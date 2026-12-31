namespace Benday.Presentation.Wpf.Controls;

/// <summary>
/// A labeled single-line text box for a ViewModelField. It binds to the field's Text, so it works for string, number, date and time fields, and text that does not parse shows an input error; the view model is updated as the user types.
/// </summary>
public partial class TextboxField : FieldControlBase
{
    public TextboxField()
    {
        InitializeComponent();

        _Textbox.LostFocus += OnTextboxLostFocus;
    }

    // When the user leaves the text box the field shows its value in its own format:
    // "007" becomes "7", and a currency field shows "$19.50" for "19.5".
    private void OnTextboxLostFocus(object sender, System.Windows.RoutedEventArgs e)
    {
        (DataContext as ITextField)?.FormatText();
    }
}
