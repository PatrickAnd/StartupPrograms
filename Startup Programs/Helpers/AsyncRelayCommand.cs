using Startup_Programs.Services;
using System;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Startup_Programs.Helpers;

internal class AsyncRelayCommand(Func<object?, Task> execute, Predicate<object?>? canExecute = null) : ICommand
{
#pragma warning disable CS0067 // Required by ICommand for Avalonia's binding engine; none of this app's commands need to raise it.
    public event EventHandler? CanExecuteChanged;
#pragma warning restore CS0067

    public bool CanExecute(object? parameter) => canExecute == null || canExecute(parameter);

    public void Execute(object? parameter) => _ = ExecuteAsync(parameter);

    private async Task ExecuteAsync(object? parameter)
    {
        try
        {
            await execute(parameter);
        }
        catch (Exception ex)
        {
            Logger.Error("Unhandled exception in async command", ex);
        }
    }
}
