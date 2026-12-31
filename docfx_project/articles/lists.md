# Lists

A combobox or a listbox binds to one object that holds the options and the selection.
Every sample here is also a unit test in the repository (`DocsSamplesFixture`).

## One selection

`SingleSelectListViewModel` is a list of `SelectableItem`s where one item is selected at a
time.

```csharp
var country = new SingleSelectListViewModel(new[]
{
    new SelectableItem(true, "Canada"),
    new SelectableItem(false, "Mexico"),
    new SelectableItem(false, "United States")
})
{
    LabelText = "Country"
};

// country.SelectedItem.Text is "Canada"

// selecting one item unselects the others
country.Items[2].IsSelected = true;

// or set the selected item
country.SelectedItem = country.Items[1];

// or pick by its text
country.SelectByText("Canada");
```

The first argument of `SelectableItem` is whether it starts selected; the second is the
text to show.

```xml
<!-- WPF -->
<controls:ComboboxField DataContext="{Binding Country}" />
<controls:ListboxField DataContext="{Binding Country}" />

<!-- .NET MAUI -->
<controls:ComboboxField BindingContext="{Binding Country}" />
<controls:ListboxField BindingContext="{Binding Country}" />
```

The selection and each item's `IsSelected` always agree, whichever one you set and
whichever one the control sets.

## Items with a value

An item can carry a number or a string beside its text, for the id you will save.

```csharp
var size = new SingleSelectListViewModel(new[]
{
    new SelectableItem(false, "Small", 1),
    new SelectableItem(true, "Medium", 2),
    new SelectableItem(false, "Large", 3)
});

// size.SelectedItem.Id is 2

size.SelectByValue(3);

// size.SelectedItem.Text is "Large"
```

## Several selections

`MultiSelectListViewModel` lets more than one item be selected.

```csharp
var toppings = new MultiSelectListViewModel(new List<ISelectableItem>
{
    new SelectableItem(true, "Cheese"),
    new SelectableItem(false, "Mushrooms"),
    new SelectableItem(false, "Olives")
});

toppings.Items[2].IsSelected = true;

// toppings.SelectedItems is Cheese and Olives
// toppings.HasSelectedItems is true
```

`ComboboxField` and `ListboxField` select one item at a time. For several selections, bind
the items to a list of check boxes of your own; each item has `Text` and `IsSelected`.

```xml
<!-- WPF -->
<ItemsControl ItemsSource="{Binding Toppings.Items}">
    <ItemsControl.ItemTemplate>
        <DataTemplate>
            <CheckBox Content="{Binding Text}" IsChecked="{Binding IsSelected}" />
        </DataTemplate>
    </ItemsControl.ItemTemplate>
</ItemsControl>
```

## Your own item type

`SelectableItem` is text and a value. To list your own objects, implement `ISelectable`
(one property, `IsSelected`, that raises `PropertyChanged`) and use
`SelectableCollectionViewModel<T>`.

```csharp
public class Customer : ViewModelBase, ISelectable
{
    private bool _isSelected;

    public string Name { get; set; } = string.Empty;

    public bool IsSelected
    {
        get
        {
            return _isSelected;
        }
        set
        {
            if (_isSelected != value)
            {
                _isSelected = value;
                RaisePropertyChanged(nameof(IsSelected));
            }
        }
    }
}
```

```csharp
var customers = new SelectableCollectionViewModel<Customer>();
customers.Add(new Customer { Name = "Ada" });
customers.Add(new Customer { Name = "Grace" });

customers.OnItemSelected += (sender, e) =>
{
    // e.SelectedItem is the customer that was just selected: load its details here
};

customers.Items[1].IsSelected = true;

// customers.SelectedItem.Name is "Grace"
```

It is single-select unless you set `AllowMultipleSelections = true`; `GetSelectedItems()`
returns every selected item.

## Stopping a selection

`BeforeSetSelectedItem` runs before the selection changes. Return false to refuse the
change, for example while the current item has unsaved edits.

```csharp
var hasUnsavedChanges = true;

customers.BeforeSetSelectedItem = (sender, value) => hasUnsavedChanges == false;

customers.SelectedItem = customers.Items[1];    // refused: the selection does not move
```

## Hiding, disabling and messages

A list has the same state as a field.

```csharp
country.IsVisible = false;
country.IsEnabled = false;

country.IsValid = false;
country.ValidationMessage = "Pick a country.";
```

A list does not yet have rules of its own. `ValidateWith`, `Validate()` and the message
list are on `ViewModelField<T>` only, so check a list's selection in your Save method and
set `IsValid` and `ValidationMessage` as above.

## Other things a list can do

- `Add`, `Remove` and `Clear` change the items.
- `Move(fromIndex, toIndex)` reorders them, for drag and drop, and raises `AfterMove`.
- `FilterableListViewModel<T>` adds a `Filter` text property for a search box.

## A known issue on .NET MAUI, with a fix on the way

On .NET MAUI, a `ComboboxField` that is given a new view model can write a selection into
the wrong one. The fix is merged in .NET MAUI but not yet released. The
[README](https://github.com/benday-inc/mvvm-presentation#known-issue-with-imminent-fix-comboboxfield-on-net-maui)
has the details.
