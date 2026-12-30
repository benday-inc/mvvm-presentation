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
    /// row is selected, including while a selected row is hovered or pressed. It
    /// sits on top of the row this control draws, so the first row selected in a
    /// list came out a shade darker than the theme's color. The rows draw their own
    /// selection, so the three selected-row tints are cleared for this list only.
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
        if (TrySendFocusToSelectedRow(sender, args) == true)
        {
            return;
        }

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

    /// <summary>
    /// Tab and Shift+Tab into the list land on whichever row the platform list
    /// last had as its current one, which is the first row until the user has been
    /// in the list. When the keyboard brings focus in from outside, send it to the
    /// selected row instead, as a listbox does.
    /// </summary>
    private static bool TrySendFocusToSelectedRow(
        Microsoft.UI.Xaml.UIElement list,
        Microsoft.UI.Xaml.Input.GettingFocusEventArgs args)
    {
        // a click arrives as pointer focus, and is left alone
        if (args.FocusState != Microsoft.UI.Xaml.FocusState.Keyboard ||
            args.NewFocusedElement is not Microsoft.UI.Xaml.Controls.ItemContainer ||
            IsInside(args.NewFocusedElement, list) == false ||
            ReferenceEquals(args.OldFocusedElement, list) == true ||
            IsInside(args.OldFocusedElement, list) == true)
        {
            return false;
        }

        var selectedRow = FindSelectedRow(list);

        if (selectedRow is null || ReferenceEquals(selectedRow, args.NewFocusedElement) == true)
        {
            return false;
        }

        // Redirecting this focus change would leave the platform list believing its
        // current row is still the first one, and the next arrow key would start
        // from there. Moving focus from one row to another, once this change is
        // done, is something the list keeps track of.
        list.DispatcherQueue.TryEnqueue(() =>
        {
            if (selectedRow.IsSelected == true && selectedRow.XamlRoot is not null)
            {
                selectedRow.Focus(Microsoft.UI.Xaml.FocusState.Keyboard);
            }
        });

        return true;
    }

    private static Microsoft.UI.Xaml.Controls.ItemContainer? FindSelectedRow(
        Microsoft.UI.Xaml.DependencyObject parent)
    {
        var count = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChildrenCount(parent);

        for (var index = 0; index < count; index++)
        {
            var child = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChild(parent, index);

            if (child is Microsoft.UI.Xaml.Controls.ItemContainer row)
            {
                if (row.IsSelected == true)
                {
                    return row;
                }

                // a row's own content is not searched
                continue;
            }

            var found = FindSelectedRow(child);

            if (found is not null)
            {
                return found;
            }
        }

        return null;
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
