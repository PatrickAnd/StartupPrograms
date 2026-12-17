using Startup_Programs.Helpers;
using System;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Startup_Programs.ViewModels;

/// <summary> Wraps a <see cref="TriggerButton"/> and adds Commands. </summary>
internal class ButtonViewModel
{
    private readonly TriggerButton _button;

    internal ButtonViewModel(TriggerButton button, Func<TriggerButton, Task> onPressed)
    {
        _button = button;
        PressedCommand = new AsyncRelayCommand(_ => onPressed(_button));
    }

    public string Description => _button.Description;

    public string Shortcut => _button.Shortcut;

    public ICommand PressedCommand { get; }
}
