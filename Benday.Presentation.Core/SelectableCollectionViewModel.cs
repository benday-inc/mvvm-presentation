using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;

namespace Benday.Presentation;

/// <summary>
/// View model class for representing a collection of objects that implements ISelectable. By default it only allows one item to be selected at a time and it will
/// manage the IsSelected property of the items in the collection.  If you want to allow multiple selections, set AllowMultipleSelections to true.
/// </summary>
/// <typeparam name="T"></typeparam>
public class SelectableCollectionViewModel<T> : ViewModelBase, IVisibleField where T : class, ISelectable
{
    protected ObservableCollection<T> _Items;

    public SelectableCollectionViewModel()
    {
        AllowMultipleSelections = false;
        _Items = new ObservableCollection<T>();
        VerifyEventSubscriptionsForCollection();
    }

    /// <summary>
    /// Initializes a new instance of the SelectableCollectionViewModel class with existing items or an existing ObservableCollection instance.
    /// </summary>
    /// <param name="values"></param>
    /// <exception cref="ArgumentNullException"></exception>
    public SelectableCollectionViewModel(ObservableCollection<T> values)
    {
        if (values == null)
            throw new ArgumentNullException("values", "values is null.");

        _Items = values;
        VerifyEventSubscriptionsForCollection();
    }

    /// <summary>
    /// Initializes a new instance of the SelectableCollectionViewModel class with existing items or an existing ObservableCollection instance.
    /// </summary>
    /// <param name="values"></param>
    /// <param name="selectedItem">Item in the values collection that should be selected</param>
    /// <exception cref="ArgumentNullException"></exception>
    public SelectableCollectionViewModel(ObservableCollection<T> values, T selectedItem)
        : this(values)
    {
        if (selectedItem == null)
        {
            throw new ArgumentNullException("selectedItem", "selectedItem is null.");
        }

        selectedItem.IsSelected = true;
    }

    /// <summary>
    /// Utility property to determine if the view model has a subscriber to the OnItemSelected event.
    /// </summary>
    public bool HasOnItemSelectedSubscriber
    {
        get
        {
            return OnItemSelected != null;
        }
    }

    /// <summary>
    /// Event that is raised when an item is selected.
    /// </summary>
    public event ItemSelectedEventHandler<T>? OnItemSelected;

    private void RaiseOnItemSelected(T? selectedItem)
    {
        if (OnItemSelected != null)
        {
            OnItemSelected(this, new ItemSelectedEventArgs<T>(selectedItem));
        }
    }

    /// <summary>
    /// Resets the collection to the specified values.
    /// </summary>
    /// <param name="values"></param>
    public virtual void Initialize(IEnumerable<T> values)
    {
        Items = new ObservableCollection<T>(values);
    }

    /// <summary>
    /// Clears the collection.
    /// </summary>
    public void Clear()
    {
        if (Items != null)
        {
            Items.Clear();
        }
    }

    /// <summary>
    /// Adds an item to the collection.
    /// </summary>
    /// <param name="addThis"></param>
    /// <exception cref="InvalidOperationException"></exception>
    public void Add(T addThis)
    {
        if (Items == null)
        {
            throw new InvalidOperationException("Items collection has not been initialized.");
        }
        else
        {
            Items.Add(addThis);
        }
    }

    /// <summary>
    /// Removes an item from the collection.
    /// </summary>
    /// <param name="removeThis"></param>
    /// <exception cref="InvalidOperationException"></exception>
    public void Remove(T removeThis)
    {
        if (Items == null)
        {
            throw new InvalidOperationException("Items collection has not been initialized.");
        }
        else
        {
            Items.Remove(removeThis);
            OnAfterMove(-1, -1);
        }
    }

    public readonly string ItemsPropertyName = "Items";

    /// <summary>
    /// Gets or sets the collection of items.
    /// </summary>
    public ObservableCollection<T> Items
    {
        get
        {
            if (_Items == null)
            {
                _Items = new ObservableCollection<T>();
            }

            return _Items;
        }
        protected set
        {
            if (ReferenceEquals(_Items, value) == false)
            {
                DetachFromCollection(_Items);

                _Items = value;

                VerifyEventSubscriptionsForCollection();
            }

            RaisePropertyChanged(ItemsPropertyName);
        }
    }

    /// <summary>
    /// The items this view model is currently listening to for IsSelected changes.
    /// Compared by reference so that items overriding Equals are still tracked individually.
    /// </summary>
    private readonly HashSet<ISelectable> _SubscribedItems =
        new HashSet<ISelectable>(ReferenceEqualityComparer.Instance);

    private void VerifyEventSubscriptionsForCollection()
    {
        // remove-then-add so that calling this twice for the same collection
        // never leaves two subscriptions behind
        _Items.CollectionChanged -= _items_CollectionChanged;
        _Items.CollectionChanged += _items_CollectionChanged;

        SynchronizeItemSubscriptions();
    }

    private void DetachFromCollection(ObservableCollection<T>? collection)
    {
        if (collection != null)
        {
            collection.CollectionChanged -= _items_CollectionChanged;
        }

        foreach (var item in _SubscribedItems)
        {
            item.PropertyChanged -= OnItemPropertyChanged;
        }

        _SubscribedItems.Clear();
    }

    void _items_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (ReferenceEquals(sender, _Items) == false)
        {
            // a collection this view model no longer owns
            return;
        }

        if (e.Action == NotifyCollectionChangedAction.Add && e.NewItems != null)
        {
            foreach (var item in e.NewItems)
            {
                SubscribeToINotifyPropertyChanged(item);
            }
        }
        else if (e.Action != NotifyCollectionChangedAction.Move)
        {
            // remove, replace and reset: a reset (Clear) does not say what was
            // removed, so compare what is subscribed against what is there now
            SynchronizeItemSubscriptions();
        }
    }

    /// <summary>
    /// Makes the set of subscribed items match the current contents of the collection:
    /// items that have left are unsubscribed and items that have arrived are subscribed.
    /// </summary>
    private void SynchronizeItemSubscriptions()
    {
        var current = new HashSet<ISelectable>(ReferenceEqualityComparer.Instance);

        foreach (var item in _Items)
        {
            if (item == null)
            {
                throw new InvalidOperationException("Item does not implement ISelectable.");
            }

            current.Add(item);
        }

        var departed = _SubscribedItems.Where(x => current.Contains(x) == false).ToList();

        foreach (var item in departed)
        {
            item.PropertyChanged -= OnItemPropertyChanged;
            _SubscribedItems.Remove(item);
        }

        foreach (var item in current)
        {
            SubscribeToINotifyPropertyChanged(item);
        }
    }

    private void SubscribeToINotifyPropertyChanged(object? item)
    {
        if (item is ISelectable temp)
        {
            if (_SubscribedItems.Add(temp) == true)
            {
                temp.PropertyChanged += OnItemPropertyChanged;
            }
        }
        else
        {
            throw new InvalidOperationException("Item does not implement ISelectable.");
        }
    }

    /// <summary>
    /// The number of items this view model is subscribed to for IsSelected changes.
    /// This always matches the number of distinct items in the collection and is
    /// here mostly for diagnostics and tests.
    /// </summary>
    public int SubscribedItemCount
    {
        get
        {
            return _SubscribedItems.Count;
        }
    }

    protected virtual void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ISelectable.IsSelected) &&
            sender is T senderAsTyped)
        {
            if (senderAsTyped.IsSelected == true)
            {
                if (_SelectedItem != senderAsTyped)
                {
                    SelectedItem = senderAsTyped;
                }
            }
        }
    }

    private T? GetFirstSelectedItem(ObservableCollection<T> values)
    {
        var selected = (from temp in values
                        where temp.IsSelected == true
                        select temp).FirstOrDefault();

        return selected;
    }

    /// <summary>
    /// Gets the selected items.
    /// </summary>
    /// <returns>Selected items in a new instance of List</returns>
    public List<T> GetSelectedItems()
    {
        var selected = (from temp in Items
                        where temp.IsSelected == true
                        select temp).ToList();

        return selected;
    }
    
    private const string SelectedItemPropertyName = "SelectedItem";
    private T? _SelectedItem;

    /// <summary>
    /// Gets or sets the selected item.
    /// </summary>
    public T? SelectedItem
    {
        get
        {
            if (_SelectedItem == null || _SelectedItem.IsSelected == false)
            {
                var newSelectedItem = GetFirstSelectedItem(Items);

                _SelectedItem = newSelectedItem;
            }

            return _SelectedItem;
        }
        set
        {
            if (BeforeSetSelectedItem != null && BeforeSetSelectedItem(this, value) == false)
            {
                return;
            }

            if (IgnoreRequestsToSetNullValuesAsSelected == true && value == null)
            {
                return;
            }

            var currentSelectedItem = _SelectedItem;

            if (currentSelectedItem == null && value == null)
            {
                // no change
            }
            else if (currentSelectedItem == null && value != null)
            {
                if (value.IsSelected == false)
                {
                    value.IsSelected = true;
                }

                _SelectedItem = value;

                RaiseOnItemSelected(value);
                RaisePropertyChanged(nameof(SelectedItem));
            }
            else if (currentSelectedItem != null && value == null)
            {
                _SelectedItem = value;

                if (_SelectedItem != null)
                {
                    _SelectedItem.IsSelected = true;
                }

                RaiseOnItemSelected(value);
                RaisePropertyChanged(nameof(SelectedItem));

                if (AllowMultipleSelections == false)
                {
                    currentSelectedItem.IsSelected = false;
                }
            }
            else if (currentSelectedItem != null && _SelectedItem != value)
            {
                _SelectedItem = value;

                if (value != null && value.IsSelected == false)
                {
                    value.IsSelected = true;
                }

                RaiseOnItemSelected(value);
                RaisePropertyChanged(nameof(SelectedItem));

                if (AllowMultipleSelections == false &&
                    currentSelectedItem != _SelectedItem)
                {
                    currentSelectedItem.IsSelected = false;
                }
            }
            else
            {
                Debug.WriteLine($"No change. SelectedItem is already {value}.");
            }
        }
    }

    /// <summary>
    /// Gets the number of items in the collection.
    /// </summary>
    public int Count
    {
        get
        {
            return Items.Count;
        }
    }

    private const string AllowMultipleSelectionsPropertyName = "AllowMultipleSelections";

    private bool _AllowMultipleSelections;

    /// <summary>
    /// Gets or sets a value indicating whether multiple selections are allowed.
    /// </summary>
    public bool AllowMultipleSelections
    {
        get
        {
            return _AllowMultipleSelections;
        }
        set
        {
            _AllowMultipleSelections = value;
            RaisePropertyChanged(AllowMultipleSelectionsPropertyName);
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether requests to set null values as the selected item should be ignored.
    /// When true, setting SelectedItem to null will have no effect. Default is false.
    /// </summary>
    public bool IgnoreRequestsToSetNullValuesAsSelected { get; set; } = false;

    private const string IsValidPropertyName = "IsValid";

    private bool _IsValid = true;
    /// <summary>
    /// Gets or sets a value indicating whether this view model is valid. 
    /// NOTE: this property does not do any validation, it is just a flag that can be used by the view.
    /// </summary>
    public bool IsValid
    {
        get
        {
            return _IsValid;
        }
        set
        {
            _IsValid = value;
            RaisePropertyChanged(IsValidPropertyName);
        }
    }

    private const string LabelTextPropertyName = "LabelText";

    private string _LabelText = string.Empty;
    /// <summary>
    /// The list's label. A field control shows it unless the control's own LabelText is set.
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

    private const string IsVisiblePropertyName = "IsVisible";

    private bool _IsVisible = true;

    /// <summary>
    /// Gets or sets a value indicating whether a control bound to this view model is visible.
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

    private const string ValidationMessagePropertyName = "ValidationMessage";

    private string _ValidationMessage = string.Empty;

    /// <summary>
    /// Gets or sets the message a control shows when IsValid is false.
    /// NOTE: this class does not do any validation logic on its own.  It is up to the consumer to set this value.
    /// </summary>
    public string ValidationMessage
    {
        get
        {
            return _ValidationMessage;
        }
        set
        {
            _ValidationMessage = value;
            RaisePropertyChanged(ValidationMessagePropertyName);
        }
    }

    private const string IsEnabledPropertyName = "IsEnabled";

    private bool _IsEnabled = true;
    
    

    /// <summary>
    /// Gets or sets a value indicating whether this view model is enabled.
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

    /// <summary>
    /// Delegate for intercepting selected item changes before they are applied.
    /// Return false to cancel the selection change.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="value">The proposed new selected item.</param>
    /// <returns>True to allow the selection change, false to cancel it.</returns>
    public delegate bool BeforeSetSelectedItemDelegate(object sender, T? value);

    /// <summary>
    /// Gets or sets a delegate that is called before the selected item is changed.
    /// Return false from the delegate to cancel the selection change.
    /// </summary>
    public BeforeSetSelectedItemDelegate? BeforeSetSelectedItem { get; set; }

    /// <summary>
    /// Returns the index of the specified item in the collection.
    /// </summary>
    /// <param name="item">The item to locate.</param>
    /// <returns>The zero-based index of the item, or -1 if not found.</returns>
    public int IndexOf(T item)
    {
        return Items.IndexOf(item);
    }

    /// <summary>
    /// Event raised after an item has been moved within the collection.
    /// </summary>
    public event EventHandler<MoveEventArgs<T>>? AfterMove;

    /// <summary>
    /// Moves an item from one position to another in the collection.
    /// </summary>
    /// <param name="draggedIndex">The current index of the item to move.</param>
    /// <param name="targetIndex">The index to move the item to.</param>
    public void Move(int draggedIndex, int targetIndex)
    {
        Items.Move(draggedIndex, targetIndex);
        OnAfterMove(draggedIndex, targetIndex);
    }

    /// <summary>
    /// Raises the AfterMove event.
    /// </summary>
    /// <param name="draggedIndex">The original index of the moved item.</param>
    /// <param name="targetIndex">The new index of the moved item.</param>
    protected virtual void OnAfterMove(int draggedIndex, int targetIndex)
    {
        AfterMove?.Invoke(this, new MoveEventArgs<T>(draggedIndex, targetIndex));
    }
}

