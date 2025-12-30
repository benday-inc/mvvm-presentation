
namespace Benday.Presentation.UnitTests;

public class SelectableCollectionViewModelFixture
{
    public SelectableCollectionViewModelFixture()
    {
        _SystemUnderTest = null;
        OnSelectedItemEventHandlerCallCount = 0;
    }

    public int OnSelectedItemEventHandlerCallCount { get; set; }

    private SelectableCollectionViewModel<SelectableItem>? _SystemUnderTest;

    public SelectableCollectionViewModel<SelectableItem> SystemUnderTest
    {
        get
        {
            if(_SystemUnderTest == null)
            {
                _SystemUnderTest = new SelectableCollectionViewModel<SelectableItem>();
            }

            return _SystemUnderTest;
        }
    }

    private List<SelectableItem> CreateValues()
    {
        var values = new List<SelectableItem>();

        for(var i = 0; i < 10; i++)
        {
            var temp = new SelectableItem();

            temp.IsSelected = false;
            temp.Text = $"text_{i}";
            temp.Value = $"value_{i}";

            values.Add(temp);
        }

        return values;
    }

    [Fact]
    public void InitializeFromCollectionIsCalledThereShouldNotBeASelectedItem()
    {
        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        Assert.Null(SystemUnderTest.SelectedItem);
    }

    [Fact]
    public void SelectedItemPropertyShouldBePopulatedWhenIsSelectedIsSetOnAnItem()
    {
        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        // select an item
        var expected = values[3];
        expected.IsSelected = true;

        var actual = SystemUnderTest.SelectedItem;

        Assert.NotNull(actual);
        Assert.Same(expected, actual);
    }

    [Fact]
    public void SelectedItemPropertyBeNullWhenNoSelectedItems()
    {
        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        // select an item
        var expected = values[3];
        expected.IsSelected = true;

        // unselect the item
        expected.IsSelected = false;

        var actual = SystemUnderTest.SelectedItem;

        Assert.Null(actual);
    }

    [Fact]
    public void WhenSelectedItemIsSetViaAssignmentThenIsSelectedShouldBeSetToTrueOnItem()
    {
        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        // select an item
        var expected = values[3];

        SystemUnderTest.SelectedItem = expected;

        Assert.True(expected.IsSelected);
    }

    [Fact]
    public void SingleSelectMode_OnlyOneSelectedItem_IsSelected_Assignment()
    {
        // arrange
        var values = CreateValues();
        SystemUnderTest.Initialize(values);
        var itemCount = values.Count;

        // act & assert

        Assert.True(itemCount > 0);

        for (int i = 0; i < itemCount; i++)
        {
            var item = SystemUnderTest.Items[i];

            item.IsSelected = true;

            Assert.True(item.IsSelected);

            for (int j = 0; j < itemCount; j++)
            {
                if (j == i)
                {
                    continue;
                }
                var otherItem = SystemUnderTest.Items[j];
                Assert.False(otherItem.IsSelected);
            }
        }
    }

    [Fact]
    public void SingleSelectMode_OnlyOneSelectedItem_SelectedItem_Assignment()
    {
        // arrange
        var values = CreateValues();
        SystemUnderTest.Initialize(values);
        var itemCount = values.Count;

        // act & assert

        Assert.True(itemCount > 0);

        for (int i = 0; i < itemCount; i++)
        {
            var item = SystemUnderTest.Items[i];

            SystemUnderTest.SelectedItem = item;

            Assert.True(item.IsSelected);

            for (int j = 0; j < itemCount; j++)
            {
                if (j == i)
                {
                    continue;
                }
                var otherItem = SystemUnderTest.Items[j];
                Assert.False(otherItem.IsSelected);
            }
        }
    }

    [Fact]
    public void WhenInMultiSelectModeSelectedItemIsSetViaAssignmentThenIsSelectedShouldBeSetToTrueOnItem()
    {
        SystemUnderTest.AllowMultipleSelections = true;

        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        // select an item
        var item0 = values[3];
        var item1 = values[5];

        SystemUnderTest.SelectedItem = item0;
        SystemUnderTest.SelectedItem = item1;

        Assert.True(item0.IsSelected);
        Assert.True(item1.IsSelected);
    }

    [Fact]
    public void WhenSelectedItemIsSetViaAssignmentToNullThenIsSelectedShouldBeSetToFalseOnItem()
    {
        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        // select an item
        var expected = values[3];
        SystemUnderTest.SelectedItem = expected;

        // unselect the item via assignment
        SystemUnderTest.SelectedItem = null;

        Assert.False(expected.IsSelected);
    }

    [Fact]
    public void WhenSelectedItemIsSetViaAssignmentToNullThenIsSelectedShouldBeSetToFalseOnAllItems()
    {
        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        // select an item
        var item0 = values[3];
        var item1 = values[5];
        var item2 = values[7];

        item0.IsSelected = true;
        item1.IsSelected = true;
        item2.IsSelected = true;

        // unselect the item via assignment
        SystemUnderTest.SelectedItem = null;

        foreach(var item in SystemUnderTest.Items)
        {
            Assert.False(item.IsSelected);
        }

        Assert.False(item0.IsSelected);
        Assert.False(item1.IsSelected);
        Assert.False(item2.IsSelected);
    }

    [Fact]
    public void InitializedToNotAllowMultipleSelectionsByDefault()
    { Assert.False(SystemUnderTest.AllowMultipleSelections); }

    [Fact]
    public void WhenInMultiSelectModeThenMultipleItemsCanBeSelected()
    {
        SystemUnderTest.AllowMultipleSelections = true;

        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        // select an item
        var item0 = values[3];
        var item1 = values[5];

        item0.IsSelected = true;
        item1.IsSelected = true;

        Assert.True(item0.IsSelected);
        Assert.True(item1.IsSelected);
    }

    [Fact]
    public void WhenInSingleSelectModeThenMultipleItemsCannotBeSelected()
    {
        SystemUnderTest.AllowMultipleSelections = false;

        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        // select an item
        var item0 = values[3];
        var item1 = values[5];

        item0.IsSelected = true;
        item1.IsSelected = true;

        Assert.Same(item1, SystemUnderTest.SelectedItem);
        Assert.False(item0.IsSelected);
        Assert.True(item1.IsSelected);
    }

    [Fact]
    public void OnItemSelected_TriggeredIfNewSelectedItem()
    {
        // arrange
        SystemUnderTest.AllowMultipleSelections = false;

        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        var item0 = SystemUnderTest.Items[0];
        var item1 = SystemUnderTest.Items[1];

        SystemUnderTest.OnItemSelected += SystemUnderTest_OnItemSelected;

        Assert.True(SystemUnderTest.HasOnItemSelectedSubscriber);

        Assert.Null(SystemUnderTest.SelectedItem);

        Assert.Equal(0, OnSelectedItemEventHandlerCallCount);

        // act
        SystemUnderTest.SelectedItem = item0;

        // assert
        Assert.NotEqual(0, OnSelectedItemEventHandlerCallCount);
    }

    [Fact]
    public void OnItemSelected_NotTriggeredIfSameItemIsSelectedAgain()
    {
        // arrange
        SystemUnderTest.AllowMultipleSelections = false;

        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        var item0 = SystemUnderTest.Items[0];
        var item1 = SystemUnderTest.Items[1];

        SystemUnderTest.SelectedItem = item0;

        SystemUnderTest.OnItemSelected += SystemUnderTest_OnItemSelected;

        Assert.True(SystemUnderTest.HasOnItemSelectedSubscriber);

        Assert.Same(item0, SystemUnderTest.SelectedItem);

        Assert.Equal(0, OnSelectedItemEventHandlerCallCount);

        // act

        // reselect item 0
        SystemUnderTest.SelectedItem = item0;

        // assert
        Assert.Equal(0, OnSelectedItemEventHandlerCallCount);
    }

    [Fact]
    public void OnItemSelected_TriggeredIfDifferentItemIsSelected()
    {
        // arrange
        SystemUnderTest.AllowMultipleSelections = false;

        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        var item0 = SystemUnderTest.Items[0];
        var item1 = SystemUnderTest.Items[1];

        item0.IsSelected = true;

        SystemUnderTest.OnItemSelected += SystemUnderTest_OnItemSelected;

        Assert.True(SystemUnderTest.HasOnItemSelectedSubscriber);

        Assert.Same(item0, SystemUnderTest.SelectedItem);

        Assert.Equal(0, OnSelectedItemEventHandlerCallCount);

        // act

        // select item 1
        SystemUnderTest.SelectedItem = item1;

        // assert
        Assert.NotEqual(0, OnSelectedItemEventHandlerCallCount);
        Assert.Same(item1, SystemUnderTest.SelectedItem);
    }

    private void SystemUnderTest_OnItemSelected(object? sender, ItemSelectedEventArgs<SelectableItem> e) { OnSelectedItemEventHandlerCallCount++; }

    #region Move Tests

    [Fact]
    public void Move_MovesItemFromOneIndexToAnother()
    {
        // arrange
        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        var itemToMove = SystemUnderTest.Items[0];
        var originalText = itemToMove.Text;

        // act
        SystemUnderTest.Move(0, 5);

        // assert
        Assert.Same(itemToMove, SystemUnderTest.Items[5]);
        Assert.Equal(originalText, SystemUnderTest.Items[5].Text);
    }

    [Fact]
    public void Move_RaisesAfterMoveEvent()
    {
        // arrange
        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        var afterMoveCallCount = 0;
        var capturedDraggedIndex = -1;
        var capturedTargetIndex = -1;

        SystemUnderTest.AfterMove += (sender, e) =>
        {
            afterMoveCallCount++;
            capturedDraggedIndex = e.DraggedIndex;
            capturedTargetIndex = e.TargetIndex;
        };

        // act
        SystemUnderTest.Move(2, 7);

        // assert
        Assert.Equal(1, afterMoveCallCount);
        Assert.Equal(2, capturedDraggedIndex);
        Assert.Equal(7, capturedTargetIndex);
    }

    [Fact]
    public void Move_PreservesSelectedItem()
    {
        // arrange
        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        var selectedItem = SystemUnderTest.Items[3];
        selectedItem.IsSelected = true;

        // act
        SystemUnderTest.Move(3, 7);

        // assert
        Assert.Same(selectedItem, SystemUnderTest.SelectedItem);
        Assert.True(selectedItem.IsSelected);
    }

    #endregion

    #region IndexOf Tests

    [Fact]
    public void IndexOf_ReturnsCorrectIndex()
    {
        // arrange
        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        var item = SystemUnderTest.Items[5];

        // act
        var result = SystemUnderTest.IndexOf(item);

        // assert
        Assert.Equal(5, result);
    }

    [Fact]
    public void IndexOf_ReturnsMinusOneForItemNotInCollection()
    {
        // arrange
        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        var notInCollection = new SelectableItem { Text = "not in collection", Value = "nope" };

        // act
        var result = SystemUnderTest.IndexOf(notInCollection);

        // assert
        Assert.Equal(-1, result);
    }

    #endregion

    #region BeforeSetSelectedItem Tests

    [Fact]
    public void BeforeSetSelectedItem_WhenReturnsTrue_SelectionProceeds()
    {
        // arrange
        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        var item = SystemUnderTest.Items[3];
        var delegateCalled = false;

        SystemUnderTest.BeforeSetSelectedItem = (sender, value) =>
        {
            delegateCalled = true;
            return true; // allow selection
        };

        // act
        SystemUnderTest.SelectedItem = item;

        // assert
        Assert.True(delegateCalled);
        Assert.Same(item, SystemUnderTest.SelectedItem);
        Assert.True(item.IsSelected);
    }

    [Fact]
    public void BeforeSetSelectedItem_WhenReturnsFalse_SelectionIsCancelled()
    {
        // arrange
        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        var item = SystemUnderTest.Items[3];
        var delegateCalled = false;

        SystemUnderTest.BeforeSetSelectedItem = (sender, value) =>
        {
            delegateCalled = true;
            return false; // cancel selection
        };

        // act
        SystemUnderTest.SelectedItem = item;

        // assert
        Assert.True(delegateCalled);
        Assert.Null(SystemUnderTest.SelectedItem);
        Assert.False(item.IsSelected);
    }

    [Fact]
    public void BeforeSetSelectedItem_ReceivesCorrectValue()
    {
        // arrange
        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        var item = SystemUnderTest.Items[3];
        SelectableItem? capturedValue = null;

        SystemUnderTest.BeforeSetSelectedItem = (sender, value) =>
        {
            capturedValue = value;
            return true;
        };

        // act
        SystemUnderTest.SelectedItem = item;

        // assert
        Assert.Same(item, capturedValue);
    }

    #endregion

    #region IgnoreRequestsToSetNullValuesAsSelected Tests

    [Fact]
    public void IgnoreRequestsToSetNullValuesAsSelected_WhenTrue_NullAssignmentIsIgnored()
    {
        // arrange
        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        var item = SystemUnderTest.Items[3];
        SystemUnderTest.SelectedItem = item;

        SystemUnderTest.IgnoreRequestsToSetNullValuesAsSelected = true;

        // act
        SystemUnderTest.SelectedItem = null;

        // assert
        Assert.Same(item, SystemUnderTest.SelectedItem);
        Assert.True(item.IsSelected);
    }

    [Fact]
    public void IgnoreRequestsToSetNullValuesAsSelected_WhenFalse_NullAssignmentIsAllowed()
    {
        // arrange
        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        var item = SystemUnderTest.Items[3];
        SystemUnderTest.SelectedItem = item;

        SystemUnderTest.IgnoreRequestsToSetNullValuesAsSelected = false;

        // act
        SystemUnderTest.SelectedItem = null;

        // assert
        Assert.Null(SystemUnderTest.SelectedItem);
        Assert.False(item.IsSelected);
    }

    [Fact]
    public void IgnoreRequestsToSetNullValuesAsSelected_DefaultValueIsFalse()
    {
        // assert
        Assert.False(SystemUnderTest.IgnoreRequestsToSetNullValuesAsSelected);
    }

    #endregion

    #region OnItemSelected Event with ItemSelectedEventArgs Tests

    [Fact]
    public void OnItemSelected_EventArgsContainsSelectedItem()
    {
        // arrange
        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        var item = SystemUnderTest.Items[3];
        SelectableItem? capturedSelectedItem = null;

        SystemUnderTest.OnItemSelected += (sender, e) =>
        {
            capturedSelectedItem = e.SelectedItem;
        };

        // act
        SystemUnderTest.SelectedItem = item;

        // assert
        Assert.Same(item, capturedSelectedItem);
    }

    [Fact]
    public void OnItemSelected_EventArgsContainsNullWhenSelectionCleared()
    {
        // arrange
        var values = CreateValues();
        SystemUnderTest.Initialize(values);

        var item = SystemUnderTest.Items[3];
        SystemUnderTest.SelectedItem = item;

        SelectableItem? capturedSelectedItem = item; // initialize to non-null

        SystemUnderTest.OnItemSelected += (sender, e) =>
        {
            capturedSelectedItem = e.SelectedItem;
        };

        // act
        SystemUnderTest.SelectedItem = null;

        // assert
        Assert.Null(capturedSelectedItem);
    }

    #endregion
}