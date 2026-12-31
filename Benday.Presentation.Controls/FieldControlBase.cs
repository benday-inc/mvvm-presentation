namespace Benday.Presentation.Controls;

/// <summary>
/// Base class for the field controls. A field control's BindingContext is a whole field
/// view model (a ViewModelField, a SingleSelectListViewModel, a SelectableCollectionViewModel)
/// and the control binds to that view model's Text or Items, LabelText, IsVisible, IsEnabled,
/// IsValid and ValidationMessage properties on its own:
/// <code>&lt;controls:TextboxField LabelText="First Name" BindingContext="{Binding FirstName}" /&gt;</code>
/// </summary>
public abstract class FieldControlBase : ContentView, ILabeledField
{
    /// <summary>
    /// The name every field control gives the label above the field.
    /// </summary>
    protected const string LabelName = "_Label";

    private Label? _labelPart;

    protected FieldControlBase()
    {
        // the styles and converters a field control's XAML looks up
        BendayTheme.EnsureInitialized();

        // The whole control hides when the view model's IsVisible is false. A view model
        // without an IsVisible property stays visible.
        SetBinding(IsVisibleProperty, new Binding(nameof(IVisibleField.IsVisible))
        {
            Mode = BindingMode.OneWay,
            FallbackValue = true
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

    /// <summary>
    /// Bindable property for the label text.
    /// </summary>
    public static readonly BindableProperty LabelTextProperty =
        BindableProperty.Create(
            propertyName: nameof(LabelText),
            returnType: typeof(string),
            declaringType: typeof(FieldControlBase),
            defaultValue: string.Empty,
            defaultBindingMode: BindingMode.TwoWay,
            propertyChanged: LabelTextPropertyChanged);

    // the LabelText of the view model in the BindingContext
    private static readonly BindableProperty ViewModelLabelTextProperty =
        BindableProperty.Create(
            propertyName: "ViewModelLabelText",
            returnType: typeof(string),
            declaringType: typeof(FieldControlBase),
            defaultValue: string.Empty,
            defaultBindingMode: BindingMode.OneWay,
            propertyChanged: LabelTextPropertyChanged);

    /// <summary>
    /// Sets the label text. Same as setting <see cref="LabelText"/>; null becomes an empty string.
    /// </summary>
    public void SetLabelText(string value)
    {
        LabelText = value;
    }

    private static void LabelTextPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is FieldControlBase control)
        {
            control.ShowLabelText();
        }
    }

    private void ShowLabelText()
    {
        var value = LabelText;

        if (string.IsNullOrEmpty(value) == true)
        {
            value = GetValue(ViewModelLabelTextProperty) as string ?? string.Empty;
        }

        _labelPart ??= this.FindByName<Label>(LabelName);

        if (_labelPart != null)
        {
            _labelPart.Text = value;
        }
    }
}
