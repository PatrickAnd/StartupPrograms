using Startup_Programs.Helpers;
using Startup_Programs.ViewModels;
using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Management;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;

namespace Startup_Programs.Services;

internal sealed class ConnectedDevicesMonitoringService(Settings settings, State state)
{
    private const string Win32 = "Win32_";
    private const string TargetInstance = "TargetInstance", DeviceId = "DeviceID", PnpDeviceId = $"PNP{DeviceId}";

    private const string NewlyConnectedQuery = $"""
                                                SELECT * FROM __InstanceCreationEvent WITHIN 1
                                                      WHERE {TargetInstance} ISA '{Win32}PnPEntity'
                                                """;

    private const string ConnectedQuery = $"Select * From {Win32}USBControllerDevice";

    private static readonly TimeSpan SettleDelay = TimeSpan.FromSeconds(2);

    private readonly ConcurrentDictionary<string, SemaphoreSlim> _deviceGates = new();

    private ManagementEventWatcher? _watcher;

    public void Start()
    {
        if (!OperatingSystem.IsWindows()) return;

        StartMonitoring();
        _ = CheckAllDeviceTriggersAsync();
    }

    public void Stop()
    {
        if (!OperatingSystem.IsWindows()) return;

        var watcher = _watcher;
        _watcher = null;

        if (watcher is null) return;

        try
        {
            watcher.Stop();
        }
        catch (Exception ex)
        {
            Logger.Error("Failed to stop device monitoring", ex);
        }
        finally
        {
            watcher.Dispose();
        }
    }

    private void StartMonitoring()
    {
        if (!OperatingSystem.IsWindows()) return;

        try
        {
            var query = new EventQuery(NewlyConnectedQuery);

            var watcher = new ManagementEventWatcher(query);
            watcher.EventArrived += OnDeviceEvent;
            watcher.Start();

            _watcher = watcher;
        }
        catch (Exception ex)
        {
            Logger.Error("Failed to start device monitoring", ex);
        }
    }

    private void OnDeviceEvent(object sender, EventArrivedEventArgs e)
    {
        try
        {
            if (!OperatingSystem.IsWindows()) return;

            if (e.NewEvent[TargetInstance] is not ManagementBaseObject instance) return;

            var pnpId = instance[PnpDeviceId] as string ?? instance[DeviceId] as string;
            if (pnpId is null) return;

            var device = settings.Devices.FirstOrDefault(d => MatchesDevice(d, pnpId));
            if (device is null) return;

            Logger.Info($"Device event: {pnpId}");

            _ = StartProgramIfConnectedAsync(device);
        }
        catch (Exception ex)
        {
            Logger.Error("Failed while handling device event", ex);
        }
    }

    private async Task StartProgramIfConnectedAsync(Device device)
    {
        if (!OperatingSystem.IsWindows()) return;

        var gate = _deviceGates.GetOrAdd(DeviceGateKey(device), _ => new(1, 1));

        await gate.WaitAsync();

        try
        {
            await Task.Delay(SettleDelay);

            if (!IsUsbDeviceConnected(device.Pid, device.Vid)) return;

            await StartProgram(device);
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed while starting programs for '{device.Description}'", ex);
        }
        finally
        {
            gate.Release();
        }
    }

    private async Task CheckAllDeviceTriggersAsync()
    {
        try
        {
            await Task.WhenAll(settings.Devices.Select(CheckDeviceTriggerAsync));
        }
        catch (Exception ex)
        {
            Logger.Error("Failed while checking device triggers", ex);
        }
    }

    private async Task CheckDeviceTriggerAsync(Device device)
    {
        if (!OperatingSystem.IsWindows()) return;

        if (!IsUsbDeviceConnected(device.Pid, device.Vid)) return;

        await StartProgram(device);
    }

    private async Task StartProgram(Device device)
    {
        foreach (var program in device.LaunchGroups.SelectMany(p => p.LaunchTargets))
        {
            if (program.OnlyLaunchOncePerDay && !state.IsFirstStartToday)
                Logger.Info($"Skipping '{program.StartPath}' - not the first start of the day.");
            else if (!program.IsRunning)
                await program.Start();
        }
    }

    private static bool MatchesDevice(Device device, string pnpDeviceId) =>
        device.Vid.HasValue() && device.Pid.HasValue() &&
        pnpDeviceId.Contains(device.Pid, StringComparison.OrdinalIgnoreCase) &&
        pnpDeviceId.Contains(device.Vid, StringComparison.OrdinalIgnoreCase);

    private static string DeviceGateKey(Device device) => $"{device.Vid}_{device.Pid}".ToUpperInvariant();

    [SupportedOSPlatform("windows")]
    private static bool IsUsbDeviceConnected(string pid, string vid)
    {
        if (!pid.HasValue() || !vid.HasValue()) return false;

        using var searcher = new ManagementObjectSearcher(ConnectedQuery);
        using var collection = searcher.Get();
        foreach (var device in collection)
        {
            var usbDevice = Convert.ToString(device);
            if (usbDevice != null && usbDevice.Contains(pid) && usbDevice.Contains(vid))
                return true;
        }

        return false;
    }
}
