namespace Benday.Presentation;

/// <summary>
/// Where a field's message came from. It decides what removes the message.
/// </summary>
public enum FieldMessageSource
{
    /// <summary>
    /// The text the user typed is not a valid value. Removed by the next text that
    /// parses, or when the value is set from code.
    /// </summary>
    Input,

    /// <summary>
    /// A validator failed. Removed by the next call to Validate().
    /// </summary>
    Rule,

    /// <summary>
    /// The view model set it: through AddError(), or through the IsValid and
    /// ValidationMessage setters. Removed by ClearErrors() or by IsValid = true.
    /// </summary>
    Manual
}

/// <summary>
/// One message on a field: something that is wrong with it, and where that came from.
/// </summary>
public sealed class FieldMessage
{
    internal FieldMessage(string message, FieldMessageSource source)
    {
        Message = message ?? string.Empty;
        Source = source;
    }

    /// <summary>
    /// The text of the message.
    /// </summary>
    public string Message { get; }

    /// <summary>
    /// Where the message came from.
    /// </summary>
    public FieldMessageSource Source { get; }

    public override string ToString()
    {
        return Message;
    }
}
