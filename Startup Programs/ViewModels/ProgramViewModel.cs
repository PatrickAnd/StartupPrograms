using Startup_Programs.Helpers;
using System;
using System.Windows.Input;

namespace Startup_Programs.ViewModels;

/// <summary> Wraps a <see cref="LaunchTarget"/> and adds Commands. </summary>
internal class ProgramViewModel(LaunchTarget target, Action<LaunchTarget> onRemove)
{
    public LaunchTarget Target { get; } = target;

    public ICommand RemoveCommand { get; } = new RelayCommand(_ => onRemove(target));
}
