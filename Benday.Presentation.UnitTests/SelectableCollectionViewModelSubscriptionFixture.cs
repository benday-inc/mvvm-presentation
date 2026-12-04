using System.Collections.ObjectModel;

namespace Benday.Presentation.UnitTests;

/// <summary>
/// The view model listens to each item's IsSelected. These tests pin down that it
/// listens exactly once per item, and stops listening when an item leaves.
/// </summary>
public class SelectableCollectionViewModelSubscriptionFixture
{
    private static ObservableCollection<SubscriptionCountingItem> CreateItems(int count = 5)
    {
        var items = new ObservableCollection<SubscriptionCountingItem>();

        for (var i = 0; i < count; i++)
        {
            items.Add(new SubscriptionCountingItem($"item_{i}"));
        }

        return items;
    }

    private static void AssertEachSubscribedOnce(IEnumerable<SubscriptionCountingItem> items)
    {
        items.ShouldAllSatisfy(
            x => AssertThat.AreEqual(1, x.SubscriberCount, $"Wrong subscriber count for {x}."),
            "Every item in the collection should have exactly one subscriber.");
    }

    [Fact]
    public void Constructor_WithCollection_SubscribesToEachItemOnce()
    {
        var items = CreateItems();

        var sut = new SelectableCollectionViewModel<SubscriptionCountingItem>(items);

        AssertEachSubscribedOnce(items);
        AssertThat.AreEqual(items.Count, sut.SubscribedItemCount, "SubscribedItemCount");
    }

    [Fact]
    public void Constructor_WithCollectionAndSelectedItem_SubscribesToEachItemOnce()
    {
        var items = CreateItems();

        var sut = new SelectableCollectionViewModel<SubscriptionCountingItem>(items, items[2]);

        AssertEachSubscribedOnce(items);
        AssertThat.AreSame(items[2], sut.SelectedItem, "The item passed in should be selected.");
    }

    [Fact]
    public void Constructor_WithCollectionAndSelectedItem_RaisesOnItemSelectedOncePerSelection()
    {
        var items = CreateItems();
        var sut = new SelectableCollectionViewModel<SubscriptionCountingItem>(items, items[2]);
        var callCount = 0;
        sut.OnItemSelected += (sender, e) => callCount++;

        items[4].IsSelected = true;

        AssertThat.AreEqual(1, callCount, "OnItemSelected should be raised once for one selection.");
    }

    [Fact]
    public void Add_SubscribesToTheNewItem()
    {
        var sut = new SelectableCollectionViewModel<SubscriptionCountingItem>();
        var item = new SubscriptionCountingItem("new");

        sut.Add(item);

        AssertThat.AreEqual(1, item.SubscriberCount, "A newly added item should have one subscriber.");

        item.IsSelected = true;

        AssertThat.AreSame(item, sut.SelectedItem, "Selecting an added item should update SelectedItem.");
    }

    [Fact]
    public void Add_SameInstanceTwice_SubscribesOnce()
    {
        var sut = new SelectableCollectionViewModel<SubscriptionCountingItem>();
        var item = new SubscriptionCountingItem("twice");

        sut.Add(item);
        sut.Add(item);

        AssertThat.AreEqual(1, item.SubscriberCount, "The same instance should only be subscribed once.");

        sut.Items.RemoveAt(0);

        AssertThat.AreEqual(1, item.SubscriberCount,
            "The instance is still in the collection once, so it should still be subscribed.");
    }

    [Fact]
    public void Remove_UnsubscribesFromTheRemovedItem()
    {
        var items = CreateItems();
        var sut = new SelectableCollectionViewModel<SubscriptionCountingItem>(items);
        var removed = items[1];

        sut.Remove(removed);

        AssertThat.AreEqual(0, removed.SubscriberCount, "A removed item should have no subscribers.");
        AssertEachSubscribedOnce(items);
    }

    [Fact]
    public void Remove_SelectingTheRemovedItemLaterDoesNotChangeSelectedItem()
    {
        var items = CreateItems();
        var sut = new SelectableCollectionViewModel<SubscriptionCountingItem>(items);
        var kept = items[0];
        var removed = items[1];
        kept.IsSelected = true;
        sut.Remove(removed);
        var callCount = 0;
        sut.OnItemSelected += (sender, e) => callCount++;

        removed.IsSelected = true;

        AssertThat.AreSame(kept, sut.SelectedItem, "An item that is no longer in the collection should not become the selection.");
        AssertThat.IsTrue(kept.IsSelected, "The selected item should stay selected.");
        AssertThat.AreEqual(0, callCount, "OnItemSelected should not be raised for a removed item.");
    }

    [Fact]
    public void Clear_UnsubscribesFromEveryItem()
    {
        var items = CreateItems();
        var all = items.ToList();
        var sut = new SelectableCollectionViewModel<SubscriptionCountingItem>(items);

        sut.Clear();

        all.ShouldAllSatisfy(
            x => AssertThat.AreEqual(0, x.SubscriberCount, $"{x} should have no subscribers."),
            "Clearing the collection should unsubscribe from every item.");
        AssertThat.AreEqual(0, sut.SubscribedItemCount, "SubscribedItemCount");
    }

    [Fact]
    public void ReplaceItem_UnsubscribesFromTheOldItemAndSubscribesToTheNewOne()
    {
        var items = CreateItems();
        var sut = new SelectableCollectionViewModel<SubscriptionCountingItem>(items);
        var oldItem = items[3];
        var newItem = new SubscriptionCountingItem("replacement");

        sut.Items[3] = newItem;

        AssertThat.AreEqual(0, oldItem.SubscriberCount, "The replaced item should have no subscribers.");
        AssertThat.AreEqual(1, newItem.SubscriberCount, "The replacement should have one subscriber.");
    }

    [Fact]
    public void Move_KeepsEachItemSubscribedOnce()
    {
        var items = CreateItems();
        var sut = new SelectableCollectionViewModel<SubscriptionCountingItem>(items);

        sut.Move(0, 4);

        AssertEachSubscribedOnce(items);
    }

    [Fact]
    public void Initialize_UnsubscribesFromThePreviousItems()
    {
        var oldItems = CreateItems();
        var sut = new SelectableCollectionViewModel<SubscriptionCountingItem>(oldItems);
        var newItems = CreateItems(3);

        sut.Initialize(newItems);

        oldItems.ShouldAllSatisfy(
            x => AssertThat.AreEqual(0, x.SubscriberCount, $"{x} should have no subscribers."),
            "Items from the previous collection should be unsubscribed.");
        AssertEachSubscribedOnce(newItems);
    }

    [Fact]
    public void Initialize_ChangesToThePreviousCollectionAreIgnored()
    {
        var oldItems = CreateItems();
        var sut = new SelectableCollectionViewModel<SubscriptionCountingItem>(oldItems);
        sut.Initialize(CreateItems(3));
        var stray = new SubscriptionCountingItem("stray");

        oldItems.Add(stray);

        AssertThat.AreEqual(0, stray.SubscriberCount,
            "An item added to a collection the view model no longer uses should not be subscribed.");
        AssertThat.AreEqual(3, sut.SubscribedItemCount, "SubscribedItemCount");
    }

    [Fact]
    public void Initialize_SameItemsAgain_KeepsEachItemSubscribedOnce()
    {
        var items = CreateItems();
        var sut = new SelectableCollectionViewModel<SubscriptionCountingItem>();

        sut.Initialize(items);
        sut.Initialize(items);
        sut.Initialize(items);

        AssertEachSubscribedOnce(items);
    }

    [Fact]
    public void Filter_ChangedRepeatedly_NeverSubscribesAnItemTwice()
    {
        var items = new List<SelectableItemWithCount>
        {
            new("apple"), new("apricot"), new("banana"), new("blueberry"), new("cherry")
        };
        var sut = new FilterableListViewModel<SelectableItemWithCount>();
        sut.Initialize(items);

        foreach (var filter in new[] { "a", "ap", "app", "ap", "b", "", "c", "" })
        {
            sut.Filter = filter;

            items.ShouldAllSatisfy(
                x => AssertThat.IsTrue(x.SubscriberCount <= 1,
                    $"'{x.Text}' has {x.SubscriberCount} subscribers after filter '{filter}'."),
                "No item should ever have more than one subscriber.");

            sut.Items.ShouldAllSatisfy(
                x => AssertThat.AreEqual(1, x.SubscriberCount, $"Visible item '{x.Text}' after filter '{filter}'."),
                "Every visible item should have exactly one subscriber.");
        }

        AssertThat.AreEqual(items.Count, sut.Items.Count, "An empty filter should show everything again.");
    }

    [Fact]
    public void Filter_SelectionStillWorksAfterFiltering()
    {
        var items = new List<SelectableItemWithCount>
        {
            new("apple"), new("apricot"), new("banana")
        };
        var sut = new FilterableListViewModel<SelectableItemWithCount>();
        sut.Initialize(items);
        sut.Filter = "ap";

        items[1].IsSelected = true;

        AssertThat.AreSame(items[1], sut.SelectedItem, "Selecting a visible item should update SelectedItem.");
    }

    /// <summary>
    /// A SelectableItem (for the filterable list) that also counts its subscribers.
    /// </summary>
    public class SelectableItemWithCount : ISelectableItem
    {
        private System.ComponentModel.PropertyChangedEventHandler? _PropertyChanged;

        public SelectableItemWithCount(string text)
        {
            Text = text;
            Value = text;
        }

        public int SubscriberCount => _PropertyChanged?.GetInvocationList().Length ?? 0;

        public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged
        {
            add { _PropertyChanged += value; }
            remove { _PropertyChanged -= value; }
        }

        public string Text { get; set; }
        public string Value { get; set; }
        public int Id { get; set; }
        public string TooltipText { get; set; } = string.Empty;

        private bool _IsSelected;
        public bool IsSelected
        {
            get => _IsSelected;
            set
            {
                if (_IsSelected != value)
                {
                    _IsSelected = value;
                    _PropertyChanged?.Invoke(this,
                        new System.ComponentModel.PropertyChangedEventArgs(nameof(IsSelected)));
                }
            }
        }
    }
}
