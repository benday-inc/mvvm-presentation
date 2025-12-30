using System;
using System.Linq;

namespace Benday.Presentation;

/// <summary>
/// Event arguments for the item selected event. Contains the selected item.
/// </summary>
/// <typeparam name="T">The type of the selected item.</typeparam>
public class ItemSelectedEventArgs<T> : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the ItemSelectedEventArgs class.
    /// </summary>
    /// <param name="selectedItem">The item that was selected, or null if selection was cleared.</param>
    public ItemSelectedEventArgs(T? selectedItem)
    {
        SelectedItem = selectedItem;
    }

    /// <summary>
    /// Gets the selected item, or null if selection was cleared.
    /// </summary>
    public T? SelectedItem { get; private set; }
}
