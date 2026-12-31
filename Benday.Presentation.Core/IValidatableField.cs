namespace Benday.Presentation;

/// <summary>
/// A field that can validate itself. It lets a view model validate fields of different
/// types in one loop.
/// </summary>
public interface IValidatableField
{
    /// <summary>
    /// True when the field has no messages.
    /// </summary>
    bool IsValid { get; }

    /// <summary>
    /// Runs the field's validators and returns whether the field is valid.
    /// </summary>
    bool Validate();
}
