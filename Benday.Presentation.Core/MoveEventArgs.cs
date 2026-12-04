using System;
using System.Linq;

namespace Benday.Presentation;

/// <summary>
/// Event arguments for item move operations in a SelectableCollectionViewModel.
/// Contains the original and target indices of the moved item.
/// </summary>
/// <typeparam name="T">The type of items in the collection.</typeparam>
public class MoveEventArgs<T> : EventArgs
{
    /// <summary>
    /// Gets the original index of the item before the move, or -1 if the item was removed.
    /// </summary>
    public int DraggedIndex { get; }

    /// <summary>
    /// Gets the target index where the item was moved to, or -1 if the item was removed.
    /// </summary>
    public int TargetIndex { get; }

    /// <summary>
    /// Initializes a new instance of the MoveEventArgs class.
    /// </summary>
    /// <param name="draggedIndex">The original index of the item, or -1 for removal.</param>
    /// <param name="targetIndex">The target index of the item, or -1 for removal.</param>
    public MoveEventArgs(int draggedIndex, int targetIndex)
    {
        DraggedIndex = draggedIndex;
        TargetIndex = targetIndex;
    }
}
