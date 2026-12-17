using Startup_Programs.Helpers;
using Startup_Programs.ViewModels;
using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Startup_Programs.Services;

/// <summary>
/// Minimal file logger. Disabled by default in Release builds - enable via Settings.json's <see cref="Settings.EnableLogging"/>.
/// </summary>
internal static class Logger
{
    private const string InfoLevel = "INFO";
    private const string WarnLevel = "WARN";
    private const string ErrorLevel = "ERROR";

    private static readonly string LogFile = Path.Combine(DirectoryHelpers.ResourceDirectory, $"{DirectoryHelpers.AppName}.log");
    private static readonly Lock Lock = new();

    private static bool _enabled;
    private static bool _cleared;

    static Logger()
    {
#if DEBUG
        _enabled = true;
#endif
    }

    public static void Configure(bool enabled) => _enabled |= enabled;

    public static void Info(string message,
        [CallerMemberName] string member = StringExtensions.Empty,
        [CallerFilePath] string filePath = StringExtensions.Empty,
        [CallerLineNumber] int line = 0) =>
        Write(InfoLevel, message, member, filePath, line);

    public static void Warn(string message,
        [CallerMemberName] string member = StringExtensions.Empty,
        [CallerFilePath] string filePath = StringExtensions.Empty,
        [CallerLineNumber] int line = 0) =>
        Write(WarnLevel, message, member, filePath, line);

    public static void Error(string message, Exception? exception = null,
        [CallerMemberName] string member = StringExtensions.Empty,
        [CallerFilePath] string filePath = StringExtensions.Empty,
        [CallerLineNumber] int line = 0) =>
        Write(ErrorLevel, message, member, filePath, line, exception);

    private static void Write(string level, string message, string member, string filePath, int line,
        Exception? exception = null)
    {
        if (!_enabled) return;

        try
        {
            lock (Lock)
            {
                if (!_cleared)
                {
                    File.WriteAllText(LogFile, string.Empty);
                    _cleared = true;
                }

                var caller = $"{Path.GetFileNameWithoutExtension(filePath)}.{member}:{line}";
                var entry = exception == null ? message : $"{message}: {exception}";

                File.AppendAllText(LogFile, $"{DateTime.Now:HH:mm:ss.fff} [{level}] [{caller}] {entry}{Environment.NewLine}");
            }
        }
        catch (Exception)
        {
            // Logging must never be the reason the app fails to start or a program fails to launch.
        }
    }
}
