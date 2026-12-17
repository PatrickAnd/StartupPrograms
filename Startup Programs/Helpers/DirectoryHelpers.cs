using System;
using System.IO;
using System.Reflection;

namespace Startup_Programs.Helpers;

internal static class DirectoryHelpers
{
    internal static string ResourceDirectory { get; } = Path.Combine(AppContext.BaseDirectory, "Resources");

    internal static string AppName { get; } = Assembly.GetEntryAssembly()?.GetName().Name ?? "startup";
}
