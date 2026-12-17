using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Startup_Programs.Helpers;
using Startup_Programs.ViewModels;
using System;
using System.ComponentModel;

namespace Startup_Programs;


/// <summary>Interaction logic for <see cref="SettingsView"/>.axaml.</summary>
internal partial class SettingsView : Window
{
    /// <summary>Initializes a new instance of the <see cref="SettingsView"/> class.</summary>
    public SettingsView(SettingsViewModel viewModel)
    {
        ViewModel = viewModel;
        ViewModel.RequestClose += ViewModel_RequestClose;
        ViewModel.PropertyChanged += ViewModel_PropertyChanged;
        InitializeComponent();
    }

    private SettingsViewModel ViewModel
    {
        get => (SettingsViewModel)DataContext!;
        init => DataContext = value;
    }

    private void ViewModel_RequestClose(object? sender, bool saved) => Close(saved);

    private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(SettingsViewModel.SelectedProgram)) return;

        var program = ViewModel.SelectedProgram;
        if (program == null) return;

        Dispatcher.UIThread.Post(() => FocusNewProgram(program), DispatcherPriority.Loaded);
    }

    private void FocusNewProgram(ProgramViewModel program)
    {
        ProgramsScrollViewer.ScrollToEnd();

        var container = ProgramsList.ContainerFromItem(program);
        container?.FindDescendantOfType<TextBox>()?.Focus();
    }

    private void Window_Activated(object? sender, EventArgs e) => UpdateBorderColor(true);

    private void Window_Deactivated(object? sender, EventArgs e) => UpdateBorderColor(false);

    private void UpdateBorderColor(bool active)
    {
        var key = active ? BorderBrushKeys.Active : BorderBrushKeys.Inactive;
        if (this.TryFindResource(key, out var resource) && resource is IBrush brush)
            RootBorder.BorderBrush = brush;
    }

    private void Window_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            BeginMoveDrag(e);
    }

    private void Window_KeyDown(object? sender, KeyEventArgs e) => 
        e.OnEscapePressed(()=> ViewModel.CancelCommand.Execute(null));
}
