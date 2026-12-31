using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Benday.Presentation.Wpf.ValueConverters;

namespace Benday.Presentation.Wpf.Controls;

/// <summary>
/// Base class for the field controls. A field control's DataContext is a whole field view
/// model (a ViewModelField, a SingleSelectListViewModel, a SelectableCollectionViewModel)
/// and the control binds to that view model's Text or Items, LabelText, IsVisible, IsEnabled,
/// IsValid and ValidationMessage properties on its own:
/// <code>&lt;controls:TextboxField LabelText="First Name" DataContext="{Binding FirstName}" /&gt;</code>
/// </summary>
public abstract class FieldControlBase : UserControl, ILabeledField
{
    /// <summary>
    /// A style with this key in Application.Resources replaces the built-in styles
    /// for every field control.
    /// </summary>
    private const string StyleKeyThatMeansTheAppHasItsOwnStyles = "FieldLabelStyle";

    private static readonly Uri DefaultStylesUri = new Uri(
        "/Benday.Presentation.Wpf;component/Styles/Styles.xaml", UriKind.Relative);

    // one copy per UI thread: a resource dictionary belongs to the thread that loaded it
    [ThreadStatic]
    private static ResourceDictionary? _DefaultStyles;

    private static readonly VisibilityValueConverter VisibilityConverter = new();

    protected FieldControlBase()
    {
        if (TryFindResource(StyleKeyThatMeansTheAppHasItsOwnStyles) == null)
        {
            _DefaultStyles ??= (ResourceDictionary)Application.LoadComponent(DefaultStylesUri);

            Resources.MergedDictionaries.Add(_DefaultStyles);
        }

        // The whole control hides when the view model's IsVisible is false. A view model
        // without an IsVisible property (SelectableCollectionViewModel) stays visible.
        SetBinding(VisibilityProperty, new Binding(nameof(IVisibleField.IsVisible))
        {
            Converter = VisibilityConverter,
            Mode = BindingMode.OneWay,
            FallbackValue = Visibility.Visible
        });

        // The label comes from the view model's LabelText unless the control has its own.
        // A view model without a LabelText property has no label of its own.
        SetBinding(ViewModelLabelTextProperty, new Binding(nameof(LabelText))
        {
            Mode = BindingMode.OneWay,
            FallbackValue = string.Empty,
            TargetNullValue = string.Empty
        });
    }

    /// <summary>
    /// The text of the label shown above the field. When it is empty the control shows
    /// the LabelText of its view model.
    /// </summary>
    public string LabelText
    {
        get
        {
            return (string)GetValue(LabelTextProperty);
        }
        set
        {
            SetValue(LabelTextProperty, value ?? string.Empty);
        }
    }

    public static readonly DependencyProperty LabelTextProperty =
        DependencyProperty.Register(
            nameof(LabelText),
            typeof(string),
            typeof(FieldControlBase),
            new PropertyMetadata(string.Empty, LabelTextPropertyChanged));

    // the LabelText of the view model in the DataContext
    private static readonly DependencyProperty ViewModelLabelTextProperty =
        DependencyProperty.Register(
            "ViewModelLabelText",
            typeof(string),
            typeof(FieldControlBase),
            new PropertyMetadata(string.Empty, LabelTextPropertyChanged));

    private static readonly DependencyPropertyKey DisplayLabelTextPropertyKey =
        DependencyProperty.RegisterReadOnly(
            nameof(DisplayLabelText),
            typeof(string),
            typeof(FieldControlBase),
            new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty DisplayLabelTextProperty =
        DisplayLabelTextPropertyKey.DependencyProperty;

    /// <summary>
    /// The label text the control shows: its own <see cref="LabelText"/> or, when that is
    /// empty, the LabelText of its view model.
    /// </summary>
    public string DisplayLabelText
    {
        get
        {
            return (string)GetValue(DisplayLabelTextProperty);
        }
    }

    private static void LabelTextPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is FieldControlBase control)
        {
            var value = control.LabelText;

            if (string.IsNullOrEmpty(value) == true)
            {
                value = control.GetValue(ViewModelLabelTextProperty) as string ?? string.Empty;
            }

            control.SetValue(DisplayLabelTextPropertyKey, value);
        }
    }

    /// <summary>
    /// Sets the label text. Same as setting <see cref="LabelText"/>; null becomes an empty string.
    /// </summary>
    public void SetLabelText(string value)
    {
        LabelText = value;
    }
}
