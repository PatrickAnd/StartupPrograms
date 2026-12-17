using System.Collections.Generic;

namespace Startup_Programs.ViewModels;

internal class Settings
{
    public bool EnableLogging { get; init; }

    public IReadOnlyCollection<TriggerButton> Buttons { get; set; } = [];

    public IReadOnlyCollection<Device> Devices { get; set; } = [];

    public IReadOnlyCollection<LaunchGroup> LaunchGroups { get; set; } = [];

    public IEnumerable<IHasLaunchGroups> HasLaunchGroups => [.. Buttons, .. Devices];
}
