/* Unmerged change from project 'Benday.Presentation.Controls (net8.0-android)'
Before:
namespace Benday.Presentation.Controls.Controls;
After:
using Benday;
using Benday.Presentation;
using Benday.Presentation.Controls;
using Benday.Presentation.Controls;
using Benday.Presentation.Controls.Controls;

namespace Benday.Presentation.Controls;
*/
namespace Benday.Presentation.Controls;

/// <summary>
/// A control that contains a label and a listbox. This typically is bound to an instance of 
/// SingleSelectListViewModel or SelectableCollectionViewModel.
/// </summary>
public partial class ListboxField : ContentView, ILabeledField
{
    public ListboxField()
    {
        // the styles and converters this control's XAML looks up
        BendayTheme.EnsureInitialized();

        InitializeComponent();

#if WINDOWS
        _Listbox.HandlerChanged += Listbox_HandlerChanged;
#endif
    }

#if WINDOWS
    /// <summary>
    /// On Windows the list itself is a tab stop as well as its rows, so Shift+Tab
    /// from a row stops on the list as a whole, where the arrow keys do nothing.
    /// The platform list manages its own IsTabStop (holding it at false crashes the
    /// app), so when focus arrives on the list from one of its own rows it is moved
    /// on to the control before the list.
    /// </summary>
    private void Listbox_HandlerChanged(object? sender, EventArgs e)
    {
        if (_Listbox.Handler?.PlatformView is Microsoft.UI.Xaml.UIElement list)
        {
            list.GettingFocus -= PlatformList_GettingFocus;
            list.GettingFocus += PlatformList_GettingFocus;
        }

        if (_Listbox.Handler?.PlatformView is Microsoft.UI.Xaml.FrameworkElement element)
        {
            ClearPlatformRowTints(element);
        }
    }

    /// <summary>
    /// Each platform row has an overlay that WinUI fills with a faint tint when the
    /// row is selected, hovered or pressed. It sits on top of the row this control
    /// draws, so the first row selected in a list came out a shade darker than the
    /// theme's color. The rows draw their own selection, so the tints are cleared
    /// for this list only.
    /// </summary>
    private static void ClearPlatformRowTints(Microsoft.UI.Xaml.FrameworkElement list)
    {
        string[] keys =
        [
            "ItemContainerSelectedBackground",
            "ItemContainerSelectedPointerOverBackground",
            "ItemContainerSelectedPressedBackground",
        ];

        foreach (var key in keys)
        {
            list.Resources[key] =
                new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
        }
    }

    private static void PlatformList_GettingFocus(
        Microsoft.UI.Xaml.UIElement sender,
        Microsoft.UI.Xaml.Input.GettingFocusEventArgs args)
    {
        if (ReferenceEquals(args.NewFocusedElement, sender) == false ||
            args.Direction != Microsoft.UI.Xaml.Input.FocusNavigationDirection.Previous ||
            IsInside(args.OldFocusedElement, sender) == false)
        {
            return;
        }

        // not during the focus change itself
        sender.DispatcherQueue.TryEnqueue(() =>
        {
            if (sender.XamlRoot?.Content is Microsoft.UI.Xaml.DependencyObject root)
            {
                Microsoft.UI.Xaml.Input.FocusManager.TryMoveFocus(
                    Microsoft.UI.Xaml.Input.FocusNavigationDirection.Previous,
                    new Microsoft.UI.Xaml.Input.FindNextElementOptions { SearchRoot = root });
            }
        });
    }

    private static bool IsInside(
        Microsoft.UI.Xaml.DependencyObject? element,
        Microsoft.UI.Xaml.DependencyObject ancestor)
    {
        // the list itself does not count: only one of its rows
        var current = element is null || ReferenceEquals(element, ancestor) ?
            null : Microsoft.UI.Xaml.Media.VisualTreeHelper.GetParent(element);

        while (current is not null)
        {
            if (ReferenceEquals(current, ancestor))
            {
                return true;
            }

            current = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetParent(current);
        }

        return false;
    }
#endif

    public string LabelText
    {
        get
        {
            return (string)GetValue(LabelTextProperty);
        }
        set
        {
            SetLabelText(value);
        }
    }

    public void SetLabelText(string value)
    {
        if (value == null)
        {
            SetValue(LabelTextProperty, string.Empty);
            _Label.Text = string.Empty;
        }
        else
        {
            SetValue(LabelTextProperty, value);
            _Label.Text = value;
        }
    }

    public static readonly BindableProperty LabelTextProperty =
        BindableProperty.Create(
            propertyName: nameof(LabelText),
            returnType: typeof(string),
            declaringType: typeof(ListboxField),
            defaultValue: string.Empty,
            defaultBindingMode: BindingMode.TwoWay,
            propertyChanged: DependencyPropertyUtility.LabelTextPropertyChanged);

}