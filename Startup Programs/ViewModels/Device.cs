using System.Collections.Generic;
using System.ComponentModel;

namespace Startup_Programs.ViewModels;

internal class Device : INotifyPropertyChanged, IHasLaunchGroups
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
    } = "New Device";

    public string Pid
    {
        get;
        set
        {
            if (field == value) return;

            field = value;
            OnPropertyChanged(nameof(Pid));
            OnPropertyChanged(nameof(Description));
        }
    } = string.Empty;

    public string Vid
    {
        get;
        set
        {
            if (field == value) return;

            field = value;
            OnPropertyChanged(nameof(Vid));
            OnPropertyChanged(nameof(Description));
        }
    } = string.Empty;

    /// <inheritdoc/>
    public List<int> LaunchGroupIds { get; init; } = [];

    /// <inheritdoc/>
    public IReadOnlyCollection<LaunchGroup> LaunchGroups { get; set; } = [];

    public string Description => $"{Name} (PID {Pid}, VID {Vid})";

    private void OnPropertyChanged(string prop) => PropertyChanged?.Invoke(this, new(prop));
}
