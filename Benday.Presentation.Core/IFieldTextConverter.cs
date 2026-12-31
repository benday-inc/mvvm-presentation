namespace Benday.Presentation;

/// <summary>
/// Converts a field's value to the text a user sees and the text a user types back to a
/// value. A <see cref="ViewModelField{T}"/> uses one to keep its Text and Value in step.
/// </summary>
/// <typeparam name="T">The field's value type.</typeparam>
public interface IFieldTextConverter<T>
{
    /// <summary>
    /// Returns the text to show for a value.
    /// </summary>
    string ToText(T value);

    /// <summary>
    /// Tries to turn text into a value. Returns false when the text is not a valid value.
    /// </summary>
    bool TryParse(string text, out T value);

    /// <summary>
    /// The message to show when the text is not a valid value, for example
    /// "Enter a whole number."
    /// </summary>
    string InputErrorMessage { get; }
}
