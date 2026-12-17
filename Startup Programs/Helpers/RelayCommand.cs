using System;
using System.Windows.Input;

namespace Startup_Programs.Helpers;

/// <summary>A minimal <see cref="ICommand"/> implementation for use with Avalonia bindings.</summary>
internal class RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null) : ICommand
{
#pragma warning disable CS0067 // Required by ICommand for Avalonia's binding engine; none of this app's commands need to raise it.
    public event EventHandler? CanExecuteChanged;
#pragma warning restore CS0067

    public bool CanExecute(object? parameter) => canExecute == null || canExecute(parameter);

    public void Execute(object? parameter) => execute(parameter);
}
