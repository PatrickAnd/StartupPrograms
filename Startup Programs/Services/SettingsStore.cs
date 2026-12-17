using Startup_Programs.Helpers;
using Startup_Programs.ViewModels;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Startup_Programs.Services;

/// <summary>
/// Centralizes loading and saving <see cref="Settings"/>.json so the app's startup path and the
/// Settings view's save path can't drift apart.
/// </summary>
internal class SettingsStore : ISettingsStore
{
    public string SettingsFile { get; } =
        Path.Combine(DirectoryHelpers.ResourceDirectory, $"{nameof(Settings)}.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    /// <summary>Loads Settings.json.</summary>
    public Settings? Load()
    {
        if (!File.Exists(SettingsFile)) return null;

        using var stream = File.OpenRead(SettingsFile);
        var settings = JsonSerializer.Deserialize<Settings>(stream, JsonOptions);

        if (settings != null)
            LinkLaunchGroups(settings);

        return settings;
    }

    public void Save(Settings settings)
    {
        Directory.CreateDirectory(DirectoryHelpers.ResourceDirectory);

        var json = JsonSerializer.Serialize(settings, JsonOptions);
        File.WriteAllText(SettingsFile, json);
    }

    public void LinkLaunchGroups(Settings settings) =>
        settings.HasLaunchGroups.ForEach(b => b.LaunchGroups = [.. settings.LaunchGroups.Where(p => b.LaunchGroupIds.Contains(p.Id))]);
}
