#if NETSTANDARD2_0
using System.Runtime.CompilerServices;

namespace Benday.Presentation;

/// <summary>
/// Compares objects by reference, ignoring any Equals override. .NET 5 and
/// later have System.Collections.Generic.ReferenceEqualityComparer; this is
/// the same thing for the netstandard2.0 build.
/// </summary>
internal sealed class ReferenceEqualityComparer : IEqualityComparer<object?>
{
    public static ReferenceEqualityComparer Instance { get; } = new ReferenceEqualityComparer();

    private ReferenceEqualityComparer()
    {
    }

    public new bool Equals(object? x, object? y) => ReferenceEquals(x, y);

    public int GetHashCode(object? obj) => RuntimeHelpers.GetHashCode(obj!);
}
#endif
