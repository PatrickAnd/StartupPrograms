using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Startup_Programs.ViewModels;

internal class LaunchGroup : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public int Id { get; init; }

    public string Name
    {
        get;
        set
        {
            if (field == value) return;

            field = value;
            OnPropertyChanged(nameof(Name));
        }
    } = "New Group";

    public ObservableCollection<LaunchTarget> LaunchTargets { get; init; } = [];

    private void OnPropertyChanged(string prop) => PropertyChanged?.Invoke(this, new(prop));
}
