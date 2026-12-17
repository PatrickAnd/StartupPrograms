using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Startup_Programs.ViewModels;

internal interface IHasLaunchGroups
{
    public List<int> LaunchGroupIds { get; init; }

    /// <summary>Resolved from <see cref="LaunchGroupIds"/> after loading - not persisted itself.</summary>
    [JsonIgnore]
    public IReadOnlyCollection<LaunchGroup> LaunchGroups { get; set; }
}
