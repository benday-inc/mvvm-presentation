using Benday.Presentation.Themes;
using Benday.Presentation.ValueConverters;

namespace Benday.Presentation;

/// <summary>
/// A theme for the Benday.Presentation controls: a named set of colors.
/// <see cref="Light"/> and <see cref="Dark"/> are built in, and <see cref="System"/> follows
/// the device's light or dark setting. Change the theme while the app runs with
/// <see cref="Apply(BendayTheme)"/>.
/// </summary>
public sealed class BendayTheme
{
    private static readonly object _lock = new();
    private static Application? _application;
    private static ResourceDictionary? _colors;
    private static BendayTheme? _selected;
    private static BendayTheme? _current;

    private readonly Func<ResourceDictionary>? _createColors;

    /// <summary>
    /// Creates a theme of your own.
    /// </summary>
    /// <param name="name">A name for the theme</param>
    /// <param name="createColors">Creates the resource dictionary that defines the color
    /// roles. Start from a copy of Themes/BendayLight.xaml: a role the dictionary leaves out
    /// has no value.</param>
    public BendayTheme(string name, Func<ResourceDictionary> createColors)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        _createColors = createColors ?? throw new ArgumentNullException(nameof(createColors));
    }

    private BendayTheme(string name)
    {
        Name = name;
    }

    /// <summary>
    /// The light theme: navy text on a paper background.
    /// </summary>
    public static BendayTheme Light { get; } = new("Light", () => new BendayLight());

    /// <summary>
    /// The dark theme: white text on a navy background.
    /// </summary>
    public static BendayTheme Dark { get; } = new("Dark", () => new BendayDark());

    /// <summary>
    /// Follows the device: <see cref="Dark"/> when the device is in dark mode, otherwise
    /// <see cref="Light"/>. This is the default.
    /// </summary>
    public static BendayTheme System { get; } = new("System");

    /// <summary>
    /// The name of the theme.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// The theme that was asked for. This can be <see cref="System"/>.
    /// </summary>
    public static BendayTheme Selected
    {
        get
        {
            return _selected ?? System;
        }
    }

    /// <summary>
    /// The theme whose colors are in use. When <see cref="Selected"/> is <see cref="System"/>
    /// this is <see cref="Light"/> or <see cref="Dark"/>.
    /// </summary>
    public static BendayTheme Current
    {
        get
        {
            return _current ?? Light;
        }
    }

    /// <summary>
    /// Raised after the colors in use have changed.
    /// </summary>
    public static event EventHandler? ThemeChanged;

    /// <summary>
    /// Changes the theme. The controls follow at once.
    /// </summary>
    public static void Apply(BendayTheme theme)
    {
        _selected = theme ?? throw new ArgumentNullException(nameof(theme));

        EnsureInitialized(Application.Current);

        if (_application != null)
        {
            UseColorsOf(Resolve(_application));
        }
    }

    /// <summary>
    /// Loads the tokens, the theme's colors, the field styles and the value converters into
    /// the current application's resources, if they are not there yet. The field controls
    /// call this themselves; <c>UseBendayPresentation()</c> calls it when the application
    /// is created.
    /// </summary>
    public static void EnsureInitialized()
    {
        EnsureInitialized(Application.Current);
    }

    internal static void Start(Application application, BendayTheme theme)
    {
        _selected = theme;

        EnsureInitialized(application);
        UseColorsOf(Resolve(application));
    }

    internal static void EnsureInitialized(Application? application)
    {
        if (application == null || ReferenceEquals(application, _application))
        {
            return;
        }

        lock (_lock)
        {
            if (ReferenceEquals(application, _application))
            {
                return;
            }

            if (_application != null)
            {
                _application.RequestedThemeChanged -= OnRequestedThemeChanged;
            }

            _application = application;
            _current = Resolve(application);
            _colors = _current.CreateColors();

            // In front of whatever the application merged, so that the application's
            // own dictionaries win: a later dictionary is searched first.
            AddInFront(application.Resources,
                new Tokens(), _colors, new FieldStyles(), CreateValueConverters());

            application.RequestedThemeChanged += OnRequestedThemeChanged;
        }
    }

    private ResourceDictionary CreateColors()
    {
        return _createColors!();
    }

    private static BendayTheme Resolve(Application application)
    {
        if (!ReferenceEquals(Selected, System))
        {
            return Selected;
        }

        return application.RequestedTheme == AppTheme.Dark ? Dark : Light;
    }

    private static void OnRequestedThemeChanged(object? sender, AppThemeChangedEventArgs e)
    {
        if (_application != null && ReferenceEquals(Selected, System))
        {
            UseColorsOf(Resolve(_application));
        }
    }

    private static void UseColorsOf(BendayTheme theme)
    {
        if (_application == null || ReferenceEquals(theme, Current))
        {
            return;
        }

        var merged = _application.Resources.MergedDictionaries;
        var newColors = theme.CreateColors();

        if (merged is IList<ResourceDictionary> list && _colors != null && list.IndexOf(_colors) >= 0)
        {
            // same position, so the application's dictionaries still win
            list[list.IndexOf(_colors)] = newColors;
        }
        else
        {
            if (_colors != null)
            {
                merged.Remove(_colors);
            }

            merged.Add(newColors);
        }

        _colors = newColors;
        _current = theme;

        ThemeChanged?.Invoke(null, EventArgs.Empty);
    }

    private static void AddInFront(ResourceDictionary resources, params ResourceDictionary[] dictionaries)
    {
        var merged = resources.MergedDictionaries;

        if (merged is IList<ResourceDictionary> list)
        {
            for (var index = 0; index < dictionaries.Length; index++)
            {
                list.Insert(index, dictionaries[index]);
            }
        }
        else
        {
            foreach (var dictionary in dictionaries)
            {
                merged.Add(dictionary);
            }
        }
    }

    private static ResourceDictionary CreateValueConverters()
    {
        // the keys the field controls and the WPF package use
        return new ResourceDictionary
        {
            { "VisibilityValueConverterInstance", new VisibilityValueConverter() },
            { "NotVisibilityValueConverterInstance", new NotVisibilityValueConverter() },
            { "VisibleIfNullValueConverterInstance", new VisibleIfNullValueConverter() },
            { "VisibleIfNotNullValueConverterInstance", new VisibleIfNotNullValueConverter() },
            { "ToUpperCaseValueConverterInstance", new ToUpperCaseValueConverter() },
            { "ShortDateValueConverterInstance", new ShortDateValueConverter() },
            { "SmartValueConverterInstance", new SmartValueConverter() },
        };
    }

    /// <summary>
    /// The name of the theme.
    /// </summary>
    public override string ToString()
    {
        return Name;
    }
}
