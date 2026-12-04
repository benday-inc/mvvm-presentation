using System.ComponentModel;

namespace Benday.Presentation.UnitTests;

/// <summary>
/// An ISelectable that counts how many handlers are attached to its PropertyChanged
/// event, so tests can see whether a view model subscribed, unsubscribed, or subscribed twice.
/// </summary>
public class SubscriptionCountingItem : ISelectable
{
    private PropertyChangedEventHandler? _PropertyChanged;

    public SubscriptionCountingItem(string text)
    {
        Text = text;
    }

    public string Text { get; }

    public int SubscriberCount
    {
        get
        {
            return _PropertyChanged?.GetInvocationList().Length ?? 0;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged
    {
        add { _PropertyChanged += value; }
        remove { _PropertyChanged -= value; }
    }

    private bool _IsSelected;
    public bool IsSelected
    {
        get
        {
            return _IsSelected;
        }
        set
        {
            if (_IsSelected != value)
            {
                _IsSelected = value;
                _PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSelected)));
            }
        }
    }

    public override string ToString()
    {
        return Text;
    }
}
