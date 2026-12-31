namespace Benday.Presentation;

/// <summary>
/// Ready-made validation rules for <see cref="ViewModelField{T}"/>.
/// </summary>
public static class ViewModelFieldExtensions
{
    /// <summary>
    /// Adds a rule that the value is from <paramref name="minimum"/> to
    /// <paramref name="maximum"/>, both included. A null value passes; use a required
    /// rule for that.
    /// </summary>
    /// <param name="field">The field to add the rule to.</param>
    /// <param name="minimum">The lowest valid value.</param>
    /// <param name="maximum">The highest valid value.</param>
    /// <param name="message">
    /// Optional. The message when the value is out of range; "{0}" is replaced by the
    /// field's label. The default is "Enter a value from 1 to 10."
    /// </param>
    public static ViewModelField<T> ValidateRange<T>(
        this ViewModelField<T> field, T minimum, T maximum, string? message = null)
        where T : IComparable<T>
    {
        ArgumentNullException.ThrowIfNull(field);

        message ??= $"Enter a value from {minimum} to {maximum}.";

        return field.ValidateWith(
            value => value is null ||
                (value.CompareTo(minimum) >= 0 && value.CompareTo(maximum) <= 0),
            message);
    }
}
