using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Media;
using Startup_Programs.Helpers;
using Startup_Programs.Services;
using Startup_Programs.ViewModels;
using System;
using System.ComponentModel;
using System.Threading.Tasks;

namespace Startup_Programs;

/// <summary>Interaction logic for <see cref="MainWindowView"/>.axaml.</summary>
internal partial class MainWindowView : Window
{
    private readonly ISettingsStore _settingsStore;
    private readonly Func<SettingsView> _settingsViewFactory;

    /// <summary>Initializes a new instance of the <see cref="MainWindowView"/> class.</summary>
    public MainWindowView(MainWindowViewModel viewModel, ISettingsStore settingsStore, Func<SettingsView> settingsViewFactory)
    {
        ViewModel = viewModel;
        _settingsStore = settingsStore;
        _settingsViewFactory = settingsViewFactory;
        ViewModel.RequestClose += ViewModel_RequestClose;
        ViewModel.PropertyChanged += ViewModel_PropertyChanged;
        ViewModel.RequestOpenSettings += ViewModel_RequestOpenSettings;
        InitializeComponent();
    }

    private MainWindowViewModel ViewModel
    {
        get => (MainWindowViewModel)DataContext!;
        init => DataContext = value;
    }

    private static IControlledApplicationLifetime? ApplicationLifetime =>
        Application.Current?.ApplicationLifetime as IControlledApplicationLifetime;

    private void ViewModel_RequestClose(object? sender, EventArgs e) => Hide();

    private async void ViewModel_RequestOpenSettings(object? sender, EventArgs e)
    {
        try
        {
            await OpenSettings();
        }
        catch (Exception ex)
        {
            Logger.Error("Fatal error during startup", ex);
        }
    }

    private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainWindowViewModel.IsBusy))
            Cursor = ViewModel.IsBusy ? new(StandardCursorType.Wait) : Cursor.Default;
    }

    private void Window_Opened(object? sender, EventArgs e)
    {
        if (OperatingSystem.IsWindows()) 
            WindowHelper.ForceForeground(this);
    }

    private void Window_Activated(object? sender, EventArgs e) => UpdateBorderColor(true);

    private void Window_Deactivated(object? sender, EventArgs e) => UpdateBorderColor(false);

    /// <summary>Mimics native active/inactive window border coloring by swapping <see cref="RootBorder"/>'s
    /// own drawn border - this is rendered entirely by Avalonia, so unlike a native/DWM-drawn border it
    /// isn't affected by window chrome mode or Windows version.</summary>
    private void UpdateBorderColor(bool active)
    {
        var key = active ? BorderBrushKeys.Active : BorderBrushKeys.Inactive;
        if (this.TryFindResource(key, out var resource) && resource is IBrush brush)
            RootBorder.BorderBrush = brush;
    }

    private void Window_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.OnEscapePressed(() => ApplicationLifetime?.Shutdown())) return;

        var key = e.Key.ToString();
        if (key.HasValue())
            ViewModel.OnKeyPress(key);

        Activate();
    }

    private void Window_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            BeginMoveDrag(e);
    }

    private async Task OpenSettings()
    {
        var settingsView = _settingsViewFactory();

        var saved = await settingsView.ShowDialog<bool>(this);
        if (saved)
        {
            var settings = _settingsStore.Load();
            if (settings != null)
                ViewModel.Settings = settings;
        }
    }
}
