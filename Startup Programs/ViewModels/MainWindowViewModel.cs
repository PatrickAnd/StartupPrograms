using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Startup_Programs.Helpers;
using Startup_Programs.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Startup_Programs.ViewModels;

internal class MainWindowViewModel : INotifyPropertyChanged
{
    private Settings _settings;
    private State _state;

    public event PropertyChangedEventHandler? PropertyChanged;
    public event EventHandler? RequestClose;
    public event EventHandler? RequestOpenSettings;

    public MainWindowViewModel(Settings settings, State state)
    {
        _settings = settings;
        _state = state;
        ButtonViewModels = BuildButtonViewModels(settings);
        OpenSettingsCommand = new RelayCommand(_ => RequestOpenSettings?.Invoke(this, EventArgs.Empty));
    }

    public ICommand OpenSettingsCommand { get; }

    public static string Title => "Startup Programs";

    public static string SettingsLabel => nameof(Settings);

    public ObservableCollection<ButtonViewModel> ButtonViewModels { get; private set; }

    public Settings Settings
    {
        get => _settings;
        set
        {
            if (_settings == value) return;

            _settings = value;
            ButtonViewModels = BuildButtonViewModels(value);

            OnPropertyChanged(nameof(Settings));
            OnPropertyChanged(nameof(ButtonViewModels));
        }
    }

    public bool IsBusy
    {
        get;
        private set
        {
            if (field == value) return;

            field = value;
            OnPropertyChanged(nameof(IsBusy));
        }
    }

    public void OnKeyPress(string key)
    {
        var button = ButtonViewModels.FirstOrDefault(b => b.Shortcut == key);
        button?.PressedCommand.Execute(null);
    }

    private ObservableCollection<ButtonViewModel> BuildButtonViewModels(Settings settings) =>
        [.. settings.Buttons.Select(b => new ButtonViewModel(b, OnButtonPressed))];

    private async Task OnButtonPressed(TriggerButton button)
    {
        try
        {
            await StartPrograms(button);
        }
        catch (Exception ex)
        {
            Logger.Error("Failed while starting programs", ex);
        }
        finally
        {
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
                desktop.Shutdown();
        }
    }

    private async Task StartPrograms(TriggerButton button)
    {
        List<LaunchTarget> programs = [];

        foreach (var target in button.LaunchGroups.SelectMany(p => p.LaunchTargets))
        {
            if (target.OnlyLaunchOncePerDay && !_state.IsFirstStartToday)
            {
                Logger.Info($"Skipping '{target.StartPath}' - not the first start of the day.");
                continue;
            }

            programs.Add(target);
        }

        Logger.Info($"Button '{button.Description}' pressed - starting {programs.Count} program(s).");

        try
        {
            IsBusy = true;
            await Task.WhenAll(programs.Select(async p => await p.Start()));
        }
        finally
        {
            IsBusy = false;
        }

        RequestClose?.Invoke(this, EventArgs.Empty);

    }

    private void OnPropertyChanged(string prop) => PropertyChanged?.Invoke(this, new(prop));
}
