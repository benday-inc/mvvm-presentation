using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Benday.Presentation;

/// <summary>
/// View model class that represents a field on a form. For example, "FirstName", "LastName", "Age", or "BirthDate".
/// It provides properties for validation, visibility, and enabled. If you're using Benday.Presentation.Controls, 
/// those field controls will bind to the properties on this class with a single, simple binding expression.
/// </summary>
/// <typeparam name="T">Data type being wrapped by this field. Typically types like int, string, DateTime, etc.</typeparam>
public class ViewModelField<T> : ViewModelBase, INotifyPropertyChanged, IVisibleField, IValidatableField, ITextField
{
    public ViewModelField()
    {
        _IsVisible = true;
        _IsEnabled = true;
    }

    public ViewModelField(T initialValue)
        : this()
    {
        _Value = initialValue;
    }

    private T? _Value;
    /// <summary>
    /// Gets or sets the Value of this field. This observable property.
    /// </summary>
    public T Value
    {
        get
        {
            if (_Value is null)
            {
                if (typeof(T) == typeof(string))
                {
                    T temp = (T)(object)string.Empty;

                    return temp;
                }
                else
                {
                    // default(T) is null only for reference types and Nullable<T>.
                    // A field of one of those that has no value yet reads as null.
                    return default!;
                }
            }
            return _Value;
        }
        set
        {
            // Setting the value from code rewrites the text and clears an input error,
            // even when the value itself does not change.
            SetValueCore(value, syncText: true);
        }
    }

    private void SetValueCore(T value, bool syncText)
    {
        var textBefore = Text;
        var hadInputError = _HasInputError;

        var changed = EqualityComparer<T>.Default.Equals(_Value!, value!) == false;

        if (changed == true)
        {
            _Value = value;
        }

        _HasInputError = false;

        if (syncText == true)
        {
            _Text = TextConverter.ToText(Value);

            if (_Text != textBefore)
            {
                RaisePropertyChanged(TextPropertyName);
            }
        }

        if (hadInputError == true)
        {
            RaiseMessagesChanged();
        }

        if (changed == true)
        {
            RaisePropertyChanged("Value");
            RaiseOnValueChanged();

            if (ValidateOnValueChanged == true)
            {
                Validate();
            }
        }
    }

    private const string TextPropertyName = "Text";

    private string? _Text;
    /// <summary>
    /// The value as the text a user sees and types. A text box binds to this. Setting it
    /// parses the text with <see cref="TextConverter"/>: text that parses sets Value;
    /// text that does not parse leaves Value as it was and sets <see cref="HasInputError"/>.
    /// The text is kept exactly as it was typed. Setting Value rewrites it.
    /// </summary>
    public string Text
    {
        get
        {
            _Text ??= TextConverter.ToText(Value);

            return _Text;
        }
        set
        {
            var text = value ?? string.Empty;

            if (text == Text)
            {
                return;
            }

            _Text = text;
            RaisePropertyChanged(TextPropertyName);

            if (TextConverter.TryParse(text, out var parsed) == true)
            {
                SetValueCore(parsed, syncText: false);
            }
            else if (_HasInputError == false)
            {
                _HasInputError = true;
                RaiseMessagesChanged();
            }
        }
    }

    /// <summary>
    /// Rewrites Text from Value, in the converter's format: "007" becomes "7" and, with a
    /// <see cref="CurrencyTextConverter"/>, "19.5" becomes "$19.50". Text is left as the
    /// user typed it until this is called; the text controls call it when they lose
    /// focus. While there is an input error the text is left alone for the user to fix.
    /// </summary>
    public void FormatText()
    {
        if (_HasInputError == true)
        {
            return;
        }

        var text = TextConverter.ToText(Value);

        if (text != Text)
        {
            _Text = text;
            RaisePropertyChanged(TextPropertyName);
        }
    }

    private IFieldTextConverter<T>? _TextConverter;
    /// <summary>
    /// Converts between Value and Text. The default handles string, the number types,
    /// dates, times, Guid, bool, their nullable forms and any type that implements
    /// IParsable. Set it for a value object or a display format of your own.
    /// </summary>
    public IFieldTextConverter<T> TextConverter
    {
        get
        {
            _TextConverter ??= DefaultFieldTextConverters.Create<T>();

            return _TextConverter;
        }
        set
        {
            ArgumentNullException.ThrowIfNull(value);

            var textBefore = Text;
            var hadInputError = _HasInputError;

            _TextConverter = value;
            RaisePropertyChanged(nameof(TextConverter));

            // show the value the new converter's way
            _Text = value.ToText(Value);
            _HasInputError = false;

            if (_Text != textBefore)
            {
                RaisePropertyChanged(TextPropertyName);
            }

            if (hadInputError == true)
            {
                RaiseMessagesChanged();
            }
        }
    }

    private bool _HasInputError;
    /// <summary>
    /// True when the text the user typed is not a valid value. Value still holds the
    /// last valid value.
    /// </summary>
    public bool HasInputError
    {
        get
        {
            return _HasInputError;
        }
    }

    private string? _InputErrorMessage;
    /// <summary>
    /// The message shown while <see cref="HasInputError"/> is true. The default comes
    /// from <see cref="TextConverter"/> ("Enter a whole number."); set it to use your own.
    /// </summary>
    public string InputErrorMessage
    {
        get
        {
            return _InputErrorMessage ?? TextConverter.InputErrorMessage;
        }
        set
        {
            _InputErrorMessage = value;
            RaisePropertyChanged(nameof(InputErrorMessage));

            if (_HasInputError == true)
            {
                RaiseMessagesChanged();
            }
        }
    }

    private const string LabelTextPropertyName = "LabelText";

    private string _LabelText = string.Empty;
    /// <summary>
    /// The field's label. A field control shows it unless the control's own LabelText is
    /// set, and validation messages use it as the field's name.
    /// </summary>
    public string LabelText
    {
        get
        {
            return _LabelText;
        }
        set
        {
            _LabelText = value ?? string.Empty;
            RaisePropertyChanged(LabelTextPropertyName);
        }
    }

    /// <summary>
    /// Event raised when the Value property changes on this field.
    /// </summary>
    public event EventHandler? OnValueChanged;
    
    /// <summary>
    /// Raises the OnValueChanged event.
    /// </summary>
    public virtual void RaiseOnValueChanged()
    {
        var handler = OnValueChanged;

        if (handler != null)
        {
            handler(this, new EventArgs());
        }
    }

    private const string IsVisiblePropertyName = "IsVisible";

    private bool _IsVisible;
    /// <summary>
    /// Should the field be visible on the form?
    /// </summary>
    public bool IsVisible
    {
        get
        {
            return _IsVisible;
        }
        set
        {
            _IsVisible = value;
            RaisePropertyChanged(IsVisiblePropertyName);
        }
    }

    private const string IsValidPropertyName = "IsValid";

    // The IsValid and ValidationMessage setters manage one message of their own.
    private bool _ManualIsInvalid;
    private string _ManualMessage = string.Empty;

    /// <summary>
    /// True when the field has no messages: no input error, no failed validator and
    /// nothing set by the view model. Setting it to false adds a message with the text
    /// of ValidationMessage; setting it to true removes that message only, so the field
    /// stays invalid while it has an input error or a failed validator.
    /// </summary>
    public bool IsValid
    {
        get
        {
            return Messages.Count == 0;
        }
        set
        {
            _ManualIsInvalid = value == false;
            RaiseMessagesChanged();
        }
    }

    private const string IsEnabledPropertyName = "IsEnabled";

    private bool _IsEnabled;
    /// <summary>
    /// Should the field be enabled on the form?
    /// </summary>
    public bool IsEnabled
    {
        get
        {
            return _IsEnabled;
        }
        set
        {
            _IsEnabled = value;
            RaisePropertyChanged(IsEnabledPropertyName);
        }
    }

    private const string ValidationMessagePropertyName = "ValidationMessage";

    /// <summary>
    /// The text a control shows when IsValid is false. With an input error it is that
    /// message alone; otherwise it is every message, one per line. Setting it sets the
    /// text of the message that IsValid = false adds.
    /// </summary>
    public string ValidationMessage
    {
        get
        {
            if (_HasInputError == true)
            {
                return InputErrorMessage;
            }

            var messages = Messages;

            if (messages.Count == 0)
            {
                // what a valid field has always returned: the last message that was set
                return _ManualMessage;
            }

            return string.Join(
                Environment.NewLine,
                messages.Select(x => x.Message).Where(x => string.IsNullOrEmpty(x) == false));
        }
        set
        {
            _ManualMessage = value ?? string.Empty;
            RaiseMessagesChanged(includeIsValid: false);
        }
    }

    private const string MessagesPropertyName = "Messages";

    private readonly List<string> _AddedMessages = new();
    private readonly List<string> _RuleMessages = new();
    private IReadOnlyList<FieldMessage>? _Messages;

    /// <summary>
    /// Everything that is wrong with the field: the input error first, then the failed
    /// validators, then what the view model set. Empty when the field is valid.
    /// </summary>
    public IReadOnlyList<FieldMessage> Messages
    {
        get
        {
            _Messages ??= CreateMessages();

            return _Messages;
        }
    }

    private IReadOnlyList<FieldMessage> CreateMessages()
    {
        var messages = new List<FieldMessage>();

        if (_HasInputError == true)
        {
            messages.Add(new FieldMessage(InputErrorMessage, FieldMessageSource.Input));
        }

        foreach (var message in _RuleMessages)
        {
            messages.Add(new FieldMessage(message, FieldMessageSource.Rule));
        }

        if (_ManualIsInvalid == true)
        {
            messages.Add(new FieldMessage(_ManualMessage, FieldMessageSource.Manual));
        }

        foreach (var message in _AddedMessages)
        {
            messages.Add(new FieldMessage(message, FieldMessageSource.Manual));
        }

        return messages.AsReadOnly();
    }

    private void RaiseMessagesChanged(bool includeIsValid = true)
    {
        _Messages = null;

        if (includeIsValid == true)
        {
            RaisePropertyChanged(IsValidPropertyName);
        }

        RaisePropertyChanged(ValidationMessagePropertyName);
        RaisePropertyChanged(MessagesPropertyName);

        if (includeIsValid == true)
        {
            RaisePropertyChanged(nameof(HasInputError));
        }
    }

    /// <summary>
    /// Adds an error message to the field. It stays until ClearErrors() is called.
    /// </summary>
    public void AddError(string message)
    {
        _AddedMessages.Add(message ?? string.Empty);
        RaiseMessagesChanged();
    }

    /// <summary>
    /// Removes the messages the view model set: those added with AddError() and the one
    /// set through IsValid. An input error and failed validators are not removed.
    /// </summary>
    public void ClearErrors()
    {
        _AddedMessages.Clear();
        _ManualIsInvalid = false;
        RaiseMessagesChanged();
    }

    private const string NameWhenThereIsNoLabel = "value";
    private const string LabelToken = "{0}";

    private string NameForMessages
    {
        get
        {
            return string.IsNullOrWhiteSpace(_LabelText) == true ? NameWhenThereIsNoLabel : _LabelText;
        }
    }

    private string ReplaceLabelToken(string message)
    {
        return (message ?? string.Empty).Replace(LabelToken, NameForMessages);
    }

    // Each validator returns its failure messages for a value.
    private readonly List<Func<T, IEnumerable<string>>> _Validators = new();

    /// <summary>
    /// Adds a validator. A field can have several; Validate() runs all of them.
    /// </summary>
    public ViewModelField<T> ValidateWith(IFieldValidator<T> validator)
    {
        ArgumentNullException.ThrowIfNull(validator);

        _Validators.Add(value =>
            (validator.Validate(value) ?? Enumerable.Empty<string>()).Select(ReplaceLabelToken));

        return this;
    }

    /// <summary>
    /// Adds a rule as a function that returns true when the value is valid.
    /// </summary>
    /// <param name="isValid">Returns true when the value is valid.</param>
    /// <param name="message">The message when it is not. "{0}" is replaced by the field's label.</param>
    public ViewModelField<T> ValidateWith(Func<T, bool> isValid, string message)
    {
        ArgumentNullException.ThrowIfNull(isValid);

        _Validators.Add(value =>
            isValid(value) == true ? Enumerable.Empty<string>() : new[] { ReplaceLabelToken(message) });

        return this;
    }

    /// <summary>
    /// Adds a System.ComponentModel.DataAnnotations attribute as a rule, for example
    /// <c>new RequiredAttribute()</c> or <c>new RangeAttribute(1, 10)</c>.
    /// </summary>
    /// <remarks>
    /// As elsewhere in .NET, an attribute other than Required does not complain about a
    /// missing value: the empty text of a string field is given to it as null. Add a
    /// RequiredAttribute when the field must have a value.
    /// </remarks>
    /// <param name="attribute">The attribute that checks the value.</param>
    /// <param name="message">
    /// Optional. Becomes the attribute's ErrorMessage, so it takes the attribute's own
    /// tokens: "{0}" is the field's label, and a RangeAttribute has "{1}" and "{2}" for
    /// the minimum and maximum.
    /// </param>
    public ViewModelField<T> ValidateWith(ValidationAttribute attribute, string? message = null)
    {
        ArgumentNullException.ThrowIfNull(attribute);

        if (message != null)
        {
            attribute.ErrorMessage = message;
        }

        _Validators.Add(fieldValue =>
        {
            // The attributes other than Required pass a null value and leave "is there a
            // value at all" to Required. A string field is never null, so its empty text
            // is given to them as null; without this an empty email field would report
            // both "required" and "not a valid e-mail address".
            object? value = fieldValue;

            if (fieldValue is string { Length: 0 } && attribute is not RequiredAttribute)
            {
                value = null;
            }

            if (attribute.RequiresValidationContext == true)
            {
                var context = new ValidationContext(this) { DisplayName = NameForMessages };
                var result = attribute.GetValidationResult(value, context);

                return result == ValidationResult.Success ?
                    Enumerable.Empty<string>() :
                    new[] { result!.ErrorMessage ?? string.Empty };
            }

            return attribute.IsValid(value) == true ?
                Enumerable.Empty<string>() :
                new[] { attribute.FormatErrorMessage(NameForMessages) };
        });

        return this;
    }

    /// <summary>
    /// When true, Validate() runs every time Value changes. False by default, so that a
    /// new form does not open covered in errors.
    /// </summary>
    public bool ValidateOnValueChanged { get; set; }

    /// <summary>
    /// Runs the validators against Value and returns whether the field is valid. Each
    /// failure becomes a message. While there is an input error no validator runs and
    /// the result is false, because Value is not what is on screen. A field with no
    /// validators is left as it is.
    /// </summary>
    public bool Validate()
    {
        if (_HasInputError == true)
        {
            return false;
        }

        if (_Validators.Count == 0)
        {
            return IsValid;
        }

        var value = Value;

        _RuleMessages.Clear();

        foreach (var validator in _Validators)
        {
            _RuleMessages.AddRange(validator(value));
        }

        RaiseMessagesChanged();

        return IsValid;
    }

    /// <summary>
    /// Returns the Value property of this field as a string. If Value is null, returns String.Empty.
    /// </summary>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public override string ToString()
    {
        if (Value == null)
        {
            return String.Empty;
        }
        else
        {
            return Value.ToString() ??
                throw new InvalidOperationException("ViewModelField.Value got a null return value from ToString().");
        }
    }
}


