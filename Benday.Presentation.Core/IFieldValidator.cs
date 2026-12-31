namespace Benday.Presentation;

/// <summary>
/// A validation rule for a field. Implement it when a rule is reused or needs its own
/// tests; for a one-off rule, pass a function to ValidateWith() instead.
/// </summary>
/// <typeparam name="T">The field's value type.</typeparam>
public interface IFieldValidator<T>
{
    /// <summary>
    /// Checks a value and returns one message for each thing that is wrong with it.
    /// An empty result means the value is valid. "{0}" in a message is replaced by the
    /// field's label.
    /// </summary>
    IEnumerable<string> Validate(T value);
}
