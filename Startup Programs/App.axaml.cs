using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Startup_Programs.Services;
using Startup_Programs.ViewModels;
using System;

namespace Startup_Programs;

/// <inheritdoc/>
internal class App(Func<Settings> settingsFactory,
    Func<MainWindowView> mainWindowFactory, Func<ConnectedDevicesMonitoringService> deviceTriggerServiceFactory) : Application
{
    /// <inheritdoc/>
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    /// <inheritdoc/>
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            try
            {
                desktop.ShutdownMode = ShutdownMode.OnMainWindowClose;
                desktop.Exit += (_, e) => Logger.Info($"Application closing (exit code {e.ApplicationExitCode}).");

                var settings = settingsFactory();
                Logger.Configure(settings.EnableLogging);
                Logger.Info("Application starting.");

                var deviceTriggers = deviceTriggerServiceFactory();
                desktop.Exit += (_, _) => deviceTriggers.Stop();
                deviceTriggers.Start();

                desktop.MainWindow = mainWindowFactory();
            }
            catch (Exception ex)
            {
                Logger.Error("Fatal error during startup", ex);
                Environment.Exit(1);
            }
        }

        base.OnFrameworkInitializationCompleted();
    }
}
