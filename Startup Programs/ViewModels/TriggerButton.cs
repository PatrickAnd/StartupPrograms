using System.Collections.Generic;
using System.ComponentModel;
// ReSharper disable ClassNeverInstantiated.Global, MemberCanBePrivate.Global, AutoPropertyCanBeMadeGetOnly.Global, UnusedAutoPropertyAccessor.Global

namespace Startup_Programs.ViewModels;

internal class TriggerButton : INotifyPropertyChanged, IHasLaunchGroups
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public string Name
    {
        get;
        set
        {
            if (field == value) return;

            field = value;
            OnPropertyChanged(nameof(Name));
            OnPropertyChanged(nameof(Description));
        }
    } = "New Button";

    public string Shortcut
    {
        get;
        set
        {
            if (field == value) return;

            field = value;
            OnPropertyChanged(nameof(Shortcut));
            OnPropertyChanged(nameof(Description));
        }
    } = string.Empty;

    /// <inheritdoc/>
    public List<int> LaunchGroupIds { get; init; } = [];

    /// <inheritdoc/>
    public IReadOnlyCollection<LaunchGroup> LaunchGroups { get; set; } = [];

    public string Description => $"{Name} ({Shortcut})";

    private void OnPropertyChanged(string prop) => PropertyChanged?.Invoke(this, new(prop));
}
