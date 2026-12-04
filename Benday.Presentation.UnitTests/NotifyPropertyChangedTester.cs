using System;
using System.ComponentModel;

namespace Benday.Presentation.UnitTests;

public class NotifyPropertyChangedTester
{
    public NotifyPropertyChangedTester(INotifyPropertyChanged viewModel)
    {
        if (viewModel == null)
        {
            throw new ArgumentNullException(nameof(viewModel), "Argument cannot be null.");
        }

        Changes = new List<string>();

        viewModel.PropertyChanged += ViewModel_PropertyChanged;
    }

    protected virtual void OnPropertyChangedEvent(object? sender, PropertyChangedEventArgs e)
    {
        Changes.Add($"{e.PropertyName}");
    }

    private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        OnPropertyChangedEvent(sender, e);
    }

    public List<string> Changes { get; private set; }

    public void AssertChange(int changeIndex, string expectedPropertyName)
    {
        AssertThat.IsTrue(Changes.Count > changeIndex,
            $"Changes collection contains '{Changes.Count}' items and does not have an element at index '{changeIndex}'.");

        AssertThat.AreEqual(expectedPropertyName, Changes[changeIndex],
            $"Change at index '{changeIndex}' is '{Changes[changeIndex]}' and is not equal to '{expectedPropertyName}'.");
    }

    public void AssertChange(string expectedPropertyName)
    {
        Changes.ShouldContain(expectedPropertyName,
            $"Changes collection does not contain a change for a property named '{expectedPropertyName}'.");
    }

    public void AssertNoChange(string propertyName)
    {
        Changes.ShouldNotContain(propertyName,
            $"Changes collection should not contain a change for a property named '{propertyName}'.");
    }

    public void AssertChangeCount(string propertyName, int expectedCount)
    {
        AssertThat.AreEqual(expectedCount, Changes.Count(x => x == propertyName),
            $"Wrong number of changes for a property named '{propertyName}'.");
    }
}
