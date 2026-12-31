namespace Benday.Presentation;

/// <summary>
/// A field whose value is shown and typed as text. A text control calls FormatText()
/// when it loses focus, without having to know the field's value type.
/// </summary>
public interface ITextField
{
    /// <summary>
    /// The value as the text a user sees and types.
    /// </summary>
    string Text { get; set; }

    /// <summary>
    /// Rewrites Text from the value, in the field's own format.
    /// </summary>
    void FormatText();
}
