namespace Benday.Presentation.UnitTests;

/// <summary>
/// The samples in docfx_project/articles/intro.md, testing.md and lists.md, compiled and
/// run, so that the articles cannot drift away from the code. When a sample changes here,
/// change the article.
/// </summary>
public class DocsSamplesFixture
{
    // ---- intro.md: the view model

    public interface IPersonService
    {
        Task SaveAsync(string firstName, string lastName, int age, string country);
    }

    public class PersonViewModel : MessagingViewModelBase
    {
        private readonly IPersonService _service;

        public PersonViewModel(IMessageManager messages, IPersonService service) : base(messages)
        {
            _service = service;

            FirstName = new ViewModelField<string>(string.Empty) { LabelText = "First name" }
                .ValidateWith(value => !string.IsNullOrWhiteSpace(value), "{0} is required.");

            LastName = new ViewModelField<string>(string.Empty) { LabelText = "Last name" }
                .ValidateWith(value => !string.IsNullOrWhiteSpace(value), "{0} is required.");

            Age = new ViewModelField<int>(0) { LabelText = "Age" }
                .ValidateRange(0, 120);

            Country = new SingleSelectListViewModel(new[]
            {
                new SelectableItem(true, "Canada"),
                new SelectableItem(false, "United States")
            })
            {
                LabelText = "Country"
            };

            SaveCommand = new ExceptionHandlingAsyncRelayCommand(Messages, SaveAsync);
        }

        public ViewModelField<string> FirstName { get; }
        public ViewModelField<string> LastName { get; }
        public ViewModelField<int> Age { get; }
        public SingleSelectListViewModel Country { get; }

        public ExceptionHandlingAsyncRelayCommand SaveCommand { get; }

        private async Task SaveAsync()
        {
            var fields = new IValidatableField[] { FirstName, LastName, Age };

            // run every field's rules, so every field shows its messages
            var results = fields.Select(field => field.Validate()).ToList();

            if (results.Contains(false))
            {
                return;
            }

            // an exception here is caught by the command and shown to the user
            await _service.SaveAsync(
                FirstName.Value, LastName.Value, Age.Value, Country.SelectedItem?.Text ?? string.Empty);

            await Messages.ShowMessage("Saved.", "Person");
        }
    }

    // ---- testing.md: the fakes

    public class FakeMessageManager : IMessageManager
    {
        public List<Exception> Exceptions { get; } = new();

        public List<(string Message, string Title)> Messages { get; } = new();

        public Task ShowMessage(Exception ex)
        {
            Exceptions.Add(ex);

            return Task.CompletedTask;
        }

        public Task ShowMessage(string message, string title)
        {
            Messages.Add((message, title));

            return Task.CompletedTask;
        }
    }

    public class FakePersonService : IPersonService
    {
        public List<string> Saved { get; } = new();

        public Exception? ThrowThis { get; set; }

        public Task SaveAsync(string firstName, string lastName, int age, string country)
        {
            if (ThrowThis != null)
            {
                throw ThrowThis;
            }

            Saved.Add($"{firstName} {lastName}, {age}, {country}");

            return Task.CompletedTask;
        }
    }

    // ---- testing.md: the test class

    private readonly FakeMessageManager _messages = new();
    private readonly FakePersonService _service = new();

    private PersonViewModel CreateViewModel()
    {
        return new PersonViewModel(_messages, _service);
    }

    private PersonViewModel CreateValidViewModel()
    {
        var viewModel = CreateViewModel();

        viewModel.FirstName.Value = "Ada";
        viewModel.LastName.Value = "Lovelace";
        viewModel.Age.Value = 36;

        return viewModel;
    }

    [Fact]
    public async Task Save_WithAValidPerson_SavesAndSaysSo()
    {
        var viewModel = CreateValidViewModel();

        await viewModel.SaveCommand.ExecuteAsync(null);

        Assert.Equal("Ada Lovelace, 36, Canada", Assert.Single(_service.Saved));
        Assert.Equal(("Saved.", "Person"), Assert.Single(_messages.Messages));
    }

    [Fact]
    public async Task Save_WithNoFirstName_ShowsTheMessageAndDoesNotSave()
    {
        var viewModel = CreateValidViewModel();
        viewModel.FirstName.Value = string.Empty;

        await viewModel.SaveCommand.ExecuteAsync(null);

        Assert.False(viewModel.FirstName.IsValid);
        Assert.Equal("First name is required.", viewModel.FirstName.ValidationMessage);
        Assert.True(viewModel.LastName.IsValid);
        Assert.Empty(_service.Saved);
    }

    [Fact]
    public async Task Save_WithTextInAgeThatIsNotANumber_DoesNotSave()
    {
        var viewModel = CreateValidViewModel();

        viewModel.Age.Text = "thirty-six";      // what the text box does as the user types

        await viewModel.SaveCommand.ExecuteAsync(null);

        Assert.True(viewModel.Age.HasInputError);
        Assert.Equal("Enter a whole number.", viewModel.Age.ValidationMessage);
        Assert.Equal(36, viewModel.Age.Value);  // the last good value, which is not saved
        Assert.Empty(_service.Saved);
    }

    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, true)]
    [InlineData(120, true)]
    [InlineData(121, false)]
    public void Age_IsValidFromZeroTo120(int age, bool expected)
    {
        var viewModel = CreateViewModel();
        viewModel.Age.Value = age;

        Assert.Equal(expected, viewModel.Age.Validate());
    }

    [Fact]
    public async Task Save_WhenTheServiceFails_ShowsTheExceptionToTheUser()
    {
        var viewModel = CreateValidViewModel();
        _service.ThrowThis = new InvalidOperationException("The server is down.");

        await viewModel.SaveCommand.ExecuteAsync(null);

        var shown = Assert.Single(_messages.Exceptions);
        Assert.Equal("The server is down.", shown.Message);
        Assert.Empty(_messages.Messages);       // "Saved." was not shown
    }

    [Fact]
    public async Task Save_AfterTheProblemsAreFixed_ClearsTheMessages()
    {
        var viewModel = CreateViewModel();

        await viewModel.SaveCommand.ExecuteAsync(null);

        Assert.False(viewModel.FirstName.IsValid);

        viewModel.FirstName.Value = "Ada";
        viewModel.LastName.Value = "Lovelace";

        await viewModel.SaveCommand.ExecuteAsync(null);

        Assert.True(viewModel.FirstName.IsValid);
        Assert.Single(_service.Saved);
    }

    [Fact]
    public void Country_StartsOnCanadaAndCanBeChanged()
    {
        var viewModel = CreateViewModel();

        Assert.Equal("Canada", viewModel.Country.SelectedItem?.Text);

        viewModel.Country.Items[1].IsSelected = true;   // what the combobox does

        Assert.Equal("United States", viewModel.Country.SelectedItem?.Text);
        Assert.False(viewModel.Country.Items[0].IsSelected);
    }

    [Fact]
    public void FirstName_TellsTheScreenWhenItChanges()
    {
        var viewModel = CreateViewModel();
        var changed = new List<string?>();
        viewModel.FirstName.PropertyChanged += (sender, e) => changed.Add(e.PropertyName);

        viewModel.FirstName.Value = "Ada";

        Assert.Contains("Value", changed);
        Assert.Contains("Text", changed);
    }

    [Fact]
    public void AField_CanBeHiddenAndDisabled()
    {
        var viewModel = CreateViewModel();

        viewModel.Age.IsVisible = false;
        viewModel.LastName.IsEnabled = false;

        Assert.False(viewModel.Age.IsVisible);
        Assert.False(viewModel.LastName.IsEnabled);
    }

    // ---- README.md, "Events that keep logic in the view model"

    public class OrderLineViewModel
    {
        public OrderLineViewModel()
        {
            Quantity = new ViewModelField<int>(1) { LabelText = "Quantity" };
            UnitPrice = new ViewModelField<decimal>(2.50m) { LabelText = "Unit price" };
            Total = new ViewModelField<decimal>(2.50m) { LabelText = "Total" };

            // a field: recalculate when the quantity changes
            Quantity.OnValueChanged += (sender, e) => Total.Value = Quantity.Value * UnitPrice.Value;
        }

        public ViewModelField<int> Quantity { get; }
        public ViewModelField<decimal> UnitPrice { get; }
        public ViewModelField<decimal> Total { get; }
    }

    [Fact]
    public void Events_AFieldRecalculatesAnother()
    {
        using var culture = new CultureScope();
        var viewModel = new OrderLineViewModel();

        viewModel.Quantity.Text = "4";      // typed into the text box

        Assert.Equal(10.00m, viewModel.Total.Value);
        Assert.Equal("10.00", viewModel.Total.Text);
    }

    // ---- lists.md

    [Fact]
    public void Lists_SingleSelect()
    {
        var country = new SingleSelectListViewModel(new[]
        {
            new SelectableItem(true, "Canada"),
            new SelectableItem(false, "Mexico"),
            new SelectableItem(false, "United States")
        })
        {
            LabelText = "Country"
        };

        Assert.Equal("Canada", country.SelectedItem?.Text);

        // selecting one item unselects the others
        country.Items[2].IsSelected = true;

        Assert.Equal("United States", country.SelectedItem?.Text);
        Assert.False(country.Items[0].IsSelected);

        // or set the selected item
        country.SelectedItem = country.Items[1];

        Assert.True(country.Items[1].IsSelected);
        Assert.False(country.Items[2].IsSelected);

        // or pick by its text
        country.SelectByText("Canada");

        Assert.Equal("Canada", country.SelectedItem?.Text);
    }

    [Fact]
    public void Lists_ItemsWithAValue()
    {
        var size = new SingleSelectListViewModel(new[]
        {
            new SelectableItem(false, "Small", 1),
            new SelectableItem(true, "Medium", 2),
            new SelectableItem(false, "Large", 3)
        });

        Assert.Equal(2, size.SelectedItem?.Id);

        size.SelectByValue(3);

        Assert.Equal("Large", size.SelectedItem?.Text);
    }

    [Fact]
    public void Lists_MultiSelect()
    {
        var toppings = new MultiSelectListViewModel(new List<ISelectableItem>
        {
            new SelectableItem(true, "Cheese"),
            new SelectableItem(false, "Mushrooms"),
            new SelectableItem(false, "Olives")
        });

        toppings.Items[2].IsSelected = true;

        var selected = toppings.SelectedItems.Select(item => item.Text).ToList();

        Assert.Equal(new[] { "Cheese", "Olives" }, selected);
        Assert.True(toppings.HasSelectedItems);
    }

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

    [Fact]
    public void Lists_YourOwnItemType()
    {
        var customers = new SelectableCollectionViewModel<Customer>();
        customers.Add(new Customer { Name = "Ada" });
        customers.Add(new Customer { Name = "Grace" });

        var selectedNames = new List<string?>();
        customers.OnItemSelected += (sender, e) => selectedNames.Add(e.SelectedItem?.Name);

        customers.Items[1].IsSelected = true;

        Assert.Equal("Grace", customers.SelectedItem?.Name);
        Assert.Contains("Grace", selectedNames);
    }

    [Fact]
    public void Lists_StoppingASelection()
    {
        var customers = new SelectableCollectionViewModel<Customer>();
        customers.Add(new Customer { Name = "Ada", IsSelected = true });
        customers.Add(new Customer { Name = "Grace" });

        var hasUnsavedChanges = true;

        // return false to refuse the change, for example while there are unsaved edits
        customers.BeforeSetSelectedItem = (sender, value) => hasUnsavedChanges == false;

        customers.SelectedItem = customers.Items[1];

        Assert.Equal("Ada", customers.SelectedItem?.Name);

        hasUnsavedChanges = false;
        customers.SelectedItem = customers.Items[1];

        Assert.Equal("Grace", customers.SelectedItem?.Name);
    }

    [Fact]
    public void Lists_HidingDisablingAndMessages()
    {
        var country = new SingleSelectListViewModel(new[] { new SelectableItem(false, "Canada") });

        country.IsVisible = false;
        country.IsEnabled = false;

        country.IsValid = false;
        country.ValidationMessage = "Pick a country.";

        Assert.False(country.IsVisible);
        Assert.False(country.IsEnabled);
        Assert.Equal("Pick a country.", country.ValidationMessage);
    }
}
