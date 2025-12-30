using System;
using System.Linq;

namespace Benday.Presentation;

/// <summary>
/// Delegate for handling item selected events in a SelectableCollectionViewModel.
/// </summary>
/// <typeparam name="T">The type of item in the collection.</typeparam>
/// <param name="sender">The source of the event.</param>
/// <param name="e">Event arguments containing the selected item.</param>
public delegate void ItemSelectedEventHandler<T>(object sender, ItemSelectedEventArgs<T> e);
