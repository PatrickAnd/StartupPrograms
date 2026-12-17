using System.Diagnostics.CodeAnalysis;

namespace Startup_Programs.Helpers;

internal static class StringExtensions
{
    public const string Empty = "";

    extension([NotNullWhen(true)] string? value)
    {
        public bool HasValue() => !string.IsNullOrEmpty(value);
    }
}
