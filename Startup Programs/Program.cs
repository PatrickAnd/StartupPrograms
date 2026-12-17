using Avalonia;
using Microsoft.Extensions.DependencyInjection;
using Startup_Programs.Helpers;
using Startup_Programs.Services;
using Startup_Programs.ViewModels;
using System;
using System.IO;
using System.Text.Json;

namespace Startup_Programs;

internal static class Program
{
    private static readonly string StateFile = Path.Combine(DirectoryHelpers.ResourceDirectory, "state.json");

    private static readonly JsonSerializerOptions StateJsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

    private static AppBuilder BuildAvaloniaApp()
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        var provider = services.BuildServiceProvider();

        return AppBuilder.Configure(() => new App(SettingsFactory(provider),
            MainWindowViewFactory(provider), DeviceTriggerServiceFactory(provider)))
            .UseWin32().UseSkia().UseHarfBuzz().WithInterFont().LogToTrace();
    }

    private static void ConfigureServices(IServiceCollection services) =>
        services.AddSingleton<ISettingsStore, SettingsStore>()
            .AddSingleton(sp => sp.GetRequiredService<ISettingsStore>().Load()
                                ?? throw new InvalidOperationException("Settings file missing or failed to parse."))
            .AddSingleton(_ => LoadState())
            .AddSingleton<ConnectedDevicesMonitoringService>()
            .AddSingleton<MainWindowViewModel>()
            .AddSingleton<MainWindowView>()
            .AddTransient<SettingsViewModel>()
            .AddTransient<SettingsView>()
            .AddSingleton(SettingsFactory)
            .AddSingleton<Func<SettingsView>>(sp => sp.GetRequiredService<SettingsView>)
            .AddSingleton(MainWindowViewFactory);

    private static Func<Settings> SettingsFactory(IServiceProvider sp) => sp.GetRequiredService<Settings>;

    private static Func<MainWindowView> MainWindowViewFactory(IServiceProvider sp) => sp.GetRequiredService<MainWindowView>;

    private static Func<ConnectedDevicesMonitoringService> DeviceTriggerServiceFactory(IServiceProvider sp) => sp.GetRequiredService<ConnectedDevicesMonitoringService>;

    private static State LoadState()
    {
        State? state = null;

        if (File.Exists(StateFile))
        {
            try
            {
                using var stream = File.OpenRead(StateFile);
                state = JsonSerializer.Deserialize<State>(stream, StateJsonOptions);
            }
            catch (Exception ex)
            {
                Logger.Warn($"Failed to read '{StateFile}', treating as first start of the day: {ex}");
            }
        }

        if (state is null || state.IsFirstStartToday)
        {
            state ??= new();
            state.MarkStartedToday();
            File.WriteAllText(StateFile, JsonSerializer.Serialize(state, StateJsonOptions));
        }

        return state;
    }
}
