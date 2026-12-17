using Startup_Programs.Helpers;
using Startup_Programs.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;

namespace Startup_Programs.ViewModels;

/// <summary>Amend the stored <see cref="Settings"/> values.</summary>
internal class SettingsViewModel : INotifyPropertyChanged
{
    private readonly ISettingsStore _settingsStore;
    private readonly Settings _settings;

    public event PropertyChangedEventHandler? PropertyChanged;

    public event EventHandler<bool>? RequestClose;

    public SettingsViewModel(ISettingsStore settingsStore)
    {
        _settingsStore = settingsStore;
        _settings = settingsStore.Load() ?? new Settings();

        LaunchGroups = [.. _settings.LaunchGroups];
        Buttons = [.. _settings.Buttons];
        Devices = [.. _settings.Devices];

        AddLaunchGroupCommand = new RelayCommand(_ => AddLaunchGroup());
        RemoveLaunchGroupCommand = new RelayCommand(_ => RemoveLaunchGroup());
        AddProgramCommand = new RelayCommand(_ => AddProgram());

        AddButtonCommand = new RelayCommand(_ => AddButton());
        RemoveButtonCommand = new RelayCommand(_ => RemoveButton());

        AddDeviceCommand = new RelayCommand(_ => AddDevice());
        RemoveDeviceCommand = new RelayCommand(_ => RemoveDevice());

        SaveCommand = new RelayCommand(_ => Save());
        CancelCommand = new RelayCommand(_ => RequestClose?.Invoke(this, false));
    }

    public static string Title => nameof(Settings);

    public ObservableCollection<LaunchGroup> LaunchGroups { get; }

    public ObservableCollection<TriggerButton> Buttons { get; }

    public ObservableCollection<Device> Devices { get; }

    public ObservableCollection<GroupMembershipOption> ButtonGroupOptions { get; } = [];

    public ObservableCollection<GroupMembershipOption> DeviceGroupOptions { get; } = [];

    public ObservableCollection<ProgramViewModel> ProgramViewModels { get; } = [];

    public LaunchGroup? SelectedLaunchGroup
    {
        get;
        set
        {
            if (field == value) return;

            field = value;
            OnPropertyChanged(nameof(SelectedLaunchGroup));
            OnPropertyChanged(nameof(HasSelectedLaunchGroup));
            RefreshProgramViewModels();
        }
    }

    public ProgramViewModel? SelectedProgram
    {
        get;
        set
        {
            if (field == value) return;

            field = value;
            OnPropertyChanged(nameof(SelectedProgram));
        }
    }

    public TriggerButton? SelectedButton
    {
        get;
        set
        {
            if (field == value) return;

            field = value;
            OnPropertyChanged(nameof(SelectedButton));
            OnPropertyChanged(nameof(HasSelectedButton));
            RefreshButtonGroupOptions();
        }
    }

    public Device? SelectedDevice
    {
        get;
        set
        {
            if (field == value) return;

            field = value;
            OnPropertyChanged(nameof(SelectedDevice));
            OnPropertyChanged(nameof(HasSelectedDevice));
            RefreshDeviceGroupOptions();
        }
    }

    public bool HasSelectedLaunchGroup => SelectedLaunchGroup != null;

    public bool HasSelectedButton => SelectedButton != null;

    public bool HasSelectedDevice => SelectedDevice != null;

    public ICommand AddLaunchGroupCommand { get; }

    public ICommand RemoveLaunchGroupCommand { get; }

    public ICommand AddProgramCommand { get; }

    public ICommand AddButtonCommand { get; }

    public ICommand RemoveButtonCommand { get; }

    public ICommand AddDeviceCommand { get; }

    public ICommand RemoveDeviceCommand { get; }

    public ICommand SaveCommand { get; }

    public ICommand CancelCommand { get; }

    private void AddLaunchGroup()
    {
        var nextId = LaunchGroups.Count == 0 ? 1 : LaunchGroups.Max(g => g.Id) + 1;
        var group = new LaunchGroup { Id = nextId };

        LaunchGroups.Add(group);
        SelectedLaunchGroup = group;
    }

    private void RemoveLaunchGroup()
    {
        if (SelectedLaunchGroup == null) return;

        LaunchGroups.Remove(SelectedLaunchGroup);
        SelectedLaunchGroup = null;

        RefreshButtonGroupOptions();
        RefreshDeviceGroupOptions();
    }

    private void AddProgram()
    {
        if (SelectedLaunchGroup == null) return;

        var target = new LaunchTarget();
        SelectedLaunchGroup.LaunchTargets.Add(target);

        var viewModel = new ProgramViewModel(target, RemoveProgram);
        ProgramViewModels.Add(viewModel);
        SelectedProgram = viewModel;
    }

    private void RemoveProgram(LaunchTarget target)
    {
        if (SelectedLaunchGroup == null) return;

        SelectedLaunchGroup.LaunchTargets.Remove(target);

        var viewModel = ProgramViewModels.FirstOrDefault(p => p.Target == target);
        if (viewModel == null) return;

        ProgramViewModels.Remove(viewModel);
        if (SelectedProgram == viewModel) 
            SelectedProgram = null;
    }

    private void RefreshProgramViewModels()
    {
        ProgramViewModels.Clear();
        SelectedLaunchGroup?.LaunchTargets.ForEach(t=> ProgramViewModels.Add(new(t, RemoveProgram)));
    }

    private void AddButton()
    {
        TriggerButton button = new();

        Buttons.Add(button);
        SelectedButton = button;
    }

    private void RemoveButton()
    {
        if (SelectedButton == null) return;

        Buttons.Remove(SelectedButton);
        SelectedButton = null;
    }

    private void AddDevice()
    {
        Device device = new();

        Devices.Add(device);
        SelectedDevice = device;
    }

    private void RemoveDevice()
    {
        if (SelectedDevice == null) return;

        Devices.Remove(SelectedDevice);
        SelectedDevice = null;
    }

    private void RefreshButtonGroupOptions()
    {
        foreach (var option in ButtonGroupOptions)
            option.Dispose();
        ButtonGroupOptions.Clear();

        if (SelectedButton != null)
            LaunchGroups.ForEach(g => ButtonGroupOptions.Add(new(g, SelectedButton.LaunchGroupIds)));
    }

    private void RefreshDeviceGroupOptions()
    {
        DeviceGroupOptions.ForEach(o => o.Dispose());
        DeviceGroupOptions.Clear();

        if (SelectedDevice != null)
            LaunchGroups.ForEach(g => DeviceGroupOptions.Add(new(g, SelectedDevice.LaunchGroupIds)));
    }

    private void Save()
    {
        _settings.LaunchGroups = [.. LaunchGroups];
        _settings.Buttons = [.. Buttons];
        _settings.Devices = [.. Devices];

        _settingsStore.LinkLaunchGroups(_settings);
        _settingsStore.Save(_settings);

        RequestClose?.Invoke(this, true);
    }

    private void OnPropertyChanged(string prop) => PropertyChanged?.Invoke(this, new(prop));
}
