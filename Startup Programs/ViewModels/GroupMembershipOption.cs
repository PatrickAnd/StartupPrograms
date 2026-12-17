using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Startup_Programs.ViewModels;

/// <summary>Whether a given <see cref="LaunchGroup"/> is one of the groups a Button or Device triggers. </summary>
internal class GroupMembershipOption : INotifyPropertyChanged, IDisposable
{
    private readonly LaunchGroup _group;
    private readonly List<int> _targetGroupIds;

    public event PropertyChangedEventHandler? PropertyChanged;

    internal GroupMembershipOption(LaunchGroup group, List<int> targetGroupIds)
    {
        _group = group;
        _targetGroupIds = targetGroupIds;
        _group.PropertyChanged += Group_PropertyChanged;
    }

    public string Name => _group.Name;

    public bool IsSelected
    {
        get => _targetGroupIds.Contains(_group.Id);
        set
        {
            if (value)
            {
                if (!_targetGroupIds.Contains(_group.Id))
                    _targetGroupIds.Add(_group.Id);
            }
            else
            {
                _targetGroupIds.Remove(_group.Id);
            }

            OnPropertyChanged(nameof(IsSelected));
        }
    }

    public void Dispose() => _group.PropertyChanged -= Group_PropertyChanged;

    private void Group_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(LaunchGroup.Name))
            OnPropertyChanged(nameof(Name));
    }

    private void OnPropertyChanged(string prop) => PropertyChanged?.Invoke(this, new(prop));
}
