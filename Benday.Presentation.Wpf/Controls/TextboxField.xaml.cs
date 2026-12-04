namespace Benday.Presentation.Wpf.Controls;

/// <summary>
/// A labeled single-line text box for a ViewModelField. Works for string, int and DateTime fields; the view model is updated as the user types.
/// </summary>
public partial class TextboxField : FieldControlBase
{
    public TextboxField()
    {
        InitializeComponent();
    }
}
