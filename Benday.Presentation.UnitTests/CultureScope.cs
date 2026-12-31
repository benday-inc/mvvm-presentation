using System.Globalization;

namespace Benday.Presentation.UnitTests;

/// <summary>
/// Sets the current culture for the length of a test, so that parsing and formatting do
/// not depend on the machine that runs the tests.
/// </summary>
public sealed class CultureScope : IDisposable
{
    private readonly CultureInfo _before;

    public CultureScope(string name = "en-US")
    {
        _before = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo(name);
    }

    public void Dispose()
    {
        CultureInfo.CurrentCulture = _before;
    }
}
