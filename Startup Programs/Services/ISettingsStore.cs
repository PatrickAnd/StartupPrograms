using Startup_Programs.ViewModels;

namespace Startup_Programs.Services;

/// <summary>Loads and saves <see cref="Settings"/>.json.</summary>
internal interface ISettingsStore
{
    /// <summary>Full path to Settings.json.</summary>
    string SettingsFile { get; }

    /// <summary>Loads Settings.json.</summary>
    Settings? Load();

    void Save(Settings settings);

    void LinkLaunchGroups(Settings settings);
}
