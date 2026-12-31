using System.Globalization;

namespace Benday.Presentation;

/// <summary>
/// The text converter for any type that implements <see cref="IParsable{TSelf}"/>:
/// int, double, decimal, DateTime, DateOnly, TimeOnly, Guid and your own value objects.
/// It parses and formats with the current culture.
/// </summary>
/// <typeparam name="T">The field's value type.</typeparam>
public class ParsableTextConverter<T> : IFieldTextConverter<T> where T : IParsable<T>
{
    /// <summary>
    /// The message used when no other message is given.
    /// </summary>
    public const string DefaultInputErrorMessage = "Enter a valid value.";

    public ParsableTextConverter()
        : this(DefaultInputErrorMessage)
    {
    }

    /// <param name="inputErrorMessage">The message to show when the text does not parse.</param>
    /// <param name="format">A format string for the value's text, for example "d" for a short date. Optional.</param>
    public ParsableTextConverter(string inputErrorMessage, string? format = null)
    {
        InputErrorMessage = inputErrorMessage;
        Format = format;
    }

    /// <inheritdoc />
    public string InputErrorMessage { get; set; }

    /// <summary>
    /// The format string used to turn a value into text. Null uses the type's default.
    /// </summary>
    public string? Format { get; set; }

    /// <summary>
    /// When true, the type's default value (0, DateTime.MinValue) shows as empty text and
    /// empty text parses as the default value. When false, empty text is not a valid value.
    /// </summary>
    public bool EmptyTextIsDefault { get; set; }

    /// <inheritdoc />
    public virtual string ToText(T value)
    {
        if (value is null)
        {
            return string.Empty;
        }

        if (EmptyTextIsDefault == true &&
            EqualityComparer<T>.Default.Equals(value, default!) == true)
        {
            return string.Empty;
        }

        if (value is IFormattable formattable)
        {
            return formattable.ToString(Format, CultureInfo.CurrentCulture);
        }

        return value.ToString() ?? string.Empty;
    }

    /// <inheritdoc />
    public virtual bool TryParse(string text, out T value)
    {
        if (string.IsNullOrWhiteSpace(text) == true)
        {
            value = default!;

            return EmptyTextIsDefault;
        }

        if (T.TryParse(text, CultureInfo.CurrentCulture, out var parsed) == true)
        {
            value = parsed;

            return true;
        }

        value = default!;

        return false;
    }
}

/// <summary>
/// The text converter for a nullable value type, for example <c>int?</c>. Empty text is
/// null; anything else is parsed by a <see cref="ParsableTextConverter{T}"/>.
/// </summary>
/// <typeparam name="T">The value type inside the nullable.</typeparam>
public class NullableTextConverter<T> : IFieldTextConverter<T?> where T : struct, IParsable<T>
{
    private readonly IFieldTextConverter<T> _inner;

    public NullableTextConverter()
        : this(new ParsableTextConverter<T>())
    {
    }

    /// <param name="inner">
    /// The converter for a value that is not null, for example a
    /// <see cref="CurrencyTextConverter"/> for a <c>decimal?</c> field.
    /// </param>
    public NullableTextConverter(IFieldTextConverter<T> inner)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
    }

    /// <inheritdoc />
    public string InputErrorMessage
    {
        get
        {
            return _inner.InputErrorMessage;
        }
    }

    /// <inheritdoc />
    public string ToText(T? value)
    {
        if (value.HasValue == false)
        {
            return string.Empty;
        }

        return _inner.ToText(value.Value);
    }

    /// <inheritdoc />
    public bool TryParse(string text, out T? value)
    {
        if (string.IsNullOrWhiteSpace(text) == true)
        {
            value = null;

            return true;
        }

        if (_inner.TryParse(text, out var parsed) == true)
        {
            value = parsed;

            return true;
        }

        value = null;

        return false;
    }
}

/// <summary>
/// The text converter for a string field: the text is the value.
/// </summary>
internal sealed class StringTextConverter : IFieldTextConverter<string>
{
    public string InputErrorMessage
    {
        get
        {
            return ParsableTextConverter<int>.DefaultInputErrorMessage;
        }
    }

    public string ToText(string value)
    {
        return value ?? string.Empty;
    }

    public bool TryParse(string text, out string value)
    {
        value = text ?? string.Empty;

        return true;
    }
}

/// <summary>
/// The text converter for a type that has no text form. The value shows as its
/// ToString(); typed text is never a valid value.
/// </summary>
internal sealed class NoTextConverter<T> : IFieldTextConverter<T>
{
    public string InputErrorMessage
    {
        get
        {
            return ParsableTextConverter<int>.DefaultInputErrorMessage;
        }
    }

    public string ToText(T value)
    {
        return value?.ToString() ?? string.Empty;
    }

    public bool TryParse(string text, out T value)
    {
        value = default!;

        return false;
    }
}

/// <summary>
/// Picks the text converter a field uses when none was set.
/// </summary>
internal static class DefaultFieldTextConverters
{
    private const string WholeNumber = "Enter a whole number.";
    private const string Number = "Enter a number.";
    private const string Date = "Enter a date.";
    private const string Time = "Enter a time.";

    // The common types are listed one by one, so that nothing here needs to build a
    // generic type at run time. That matters on platforms that compile ahead of time (iOS).
    private static readonly Dictionary<Type, Func<object>> _known = CreateKnown();

    private static Dictionary<Type, Func<object>> CreateKnown()
    {
        var known = new Dictionary<Type, Func<object>>
        {
            [typeof(string)] = () => new StringTextConverter()
        };

        Add<byte>(known, WholeNumber);
        Add<short>(known, WholeNumber);
        Add<int>(known, WholeNumber);
        Add<long>(known, WholeNumber);
        Add<float>(known, Number);
        Add<double>(known, Number);
        Add<decimal>(known, Number);
        Add<DateTime>(known, Date, "d", emptyTextIsDefault: true);
        Add<DateOnly>(known, Date, "d", emptyTextIsDefault: true);
        Add<DateTimeOffset>(known, Date, null, emptyTextIsDefault: true);
        Add<TimeOnly>(known, Time, "t");
        Add<TimeSpan>(known, Time);
        Add<Guid>(known, "Enter a GUID.");
        Add<bool>(known, "Enter true or false.");

        return known;
    }

    private static void Add<T>(
        Dictionary<Type, Func<object>> known,
        string message,
        string? format = null,
        bool emptyTextIsDefault = false) where T : struct, IParsable<T>
    {
        known[typeof(T)] = () => new ParsableTextConverter<T>(message, format)
        {
            EmptyTextIsDefault = emptyTextIsDefault
        };

        known[typeof(T?)] = () => new NullableTextConverter<T>(
            new ParsableTextConverter<T>(message, format));
    }

    public static IFieldTextConverter<T> Create<T>()
    {
        if (_known.TryGetValue(typeof(T), out var create) == true)
        {
            return (IFieldTextConverter<T>)create();
        }

        return CreateForParsable<T>() ?? new NoTextConverter<T>();
    }

    /// <summary>
    /// Any other type that implements IParsable (a value object, say) gets a converter
    /// too. This builds a generic type at run time; where the platform does not allow
    /// that the field has no text form until its TextConverter is set.
    /// </summary>
    private static IFieldTextConverter<T>? CreateForParsable<T>()
    {
        try
        {
            var type = typeof(T);
            var underlying = Nullable.GetUnderlyingType(type);
            var target = underlying ?? type;

            var isParsable = target.GetInterfaces().Any(x =>
                x.IsGenericType == true &&
                x.GetGenericTypeDefinition() == typeof(IParsable<>) &&
                x.GenericTypeArguments[0] == target);

            if (isParsable == false)
            {
                return null;
            }

            var converterType = underlying == null ?
                typeof(ParsableTextConverter<>).MakeGenericType(target) :
                typeof(NullableTextConverter<>).MakeGenericType(target);

            return Activator.CreateInstance(converterType) as IFieldTextConverter<T>;
        }
        catch (Exception)
        {
            return null;
        }
    }
}
