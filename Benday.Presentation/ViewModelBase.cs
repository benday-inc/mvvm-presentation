using System;
using System.ComponentModel;
using System.Linq;

namespace Benday.Presentation;

/// <summary>
/// Base class for view models that provides an implementation of INotifyPropertyChanged.
/// </summary>
public abstract class ViewModelBase : INotifyPropertyChanged
{
    /// <summary>
    /// Raises the PropertyChanged event for the specified property name.
    /// </summary>
    /// <param name="propertyName">The name of the property that changed.</param>
    public void RaisePropertyChanged(string propertyName)
    {
        if (PropertyChanged != null)
        {
            var temp = PropertyChanged;

            if (temp != null)
            {
                temp(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }

    /// <summary>
    /// Event raised when a property value changes.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Gets a value indicating whether there is a subscriber to the PropertyChanged event.
    /// </summary>
    public bool HasPropertyChangedSubscriber
    {
        get
        {
            return PropertyChanged != null;
        }
    }


    /// <summary>
    /// Optional debugging tag for view model instances.
    /// </summary>
    public string DebuggingTag { get; set; } = String.Empty;
}


