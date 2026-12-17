using Startup_Programs.Helpers;
using Startup_Programs.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Startup_Programs.ViewModels;

internal class LaunchTarget
{
    private static readonly TimeSpan SettleDelay = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan DelayBetweenChecking = TimeSpan.FromMilliseconds(300);

    private string _expandedStartPath = string.Empty, _expandedRunningPath = string.Empty;

    public string Arguments { get; set; } = string.Empty;

    public string StartPath
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            _expandedStartPath = ExpandEnvironmentVariables(StartPath);
        }
    } = string.Empty;

    public string RunningPath
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            _expandedRunningPath = ExpandEnvironmentVariables(RunningPath);
        }
    } = string.Empty;

    public bool CloseAfterStart { get; set; }

    public bool OnlyLaunchOncePerDay { get; set; }

    public bool Minimize { get; set; } = true;

    public int StartupDelay { get; set; } = 3000;

    public bool IsRunning => CheckIfRunning(_expandedStartPath) || CheckIfRunning(_expandedRunningPath);

    private Process? _process;

    public async Task Start()
    {
        await Launch();
        await Settle();
    }

    private Task Launch()
    {
        Process? process = null;

        try
        {
            if (_expandedStartPath.HasValue() && File.Exists(_expandedStartPath))
            {
                process = new();
                process.StartInfo.WindowStyle = Minimize ? ProcessWindowStyle.Minimized : ProcessWindowStyle.Normal;
                process.StartInfo.FileName = _expandedStartPath;
                process.StartInfo.WorkingDirectory = Path.GetDirectoryName(_expandedStartPath) ?? string.Empty;

                if (Arguments.HasValue())
                    process.StartInfo.Arguments = Arguments;

                if (process.Start())
                {
                    _process = process;
                    WindowHelper.AllowForeground(process.Id);
                    Logger.Info($"Launched '{_expandedStartPath}' (PID {process.Id}).");
                }
                else
                {
                    Logger.Warn($"Process failed to start: '{_expandedStartPath}'.");
                    process.Dispose();
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to launch '{_expandedStartPath}'", ex);
            process?.Dispose();
        }

        return Task.CompletedTask;
    }

    private async Task Settle()
    {
        var process = _process;
        if (process == null) return;

        try
        {
            await Task.Delay(SettleDelay);

            if (CloseAfterStart)
            {
                var deadline = DateTime.UtcNow.AddMilliseconds(StartupDelay);
                do
                {
                    var processIds = GetMatchingProcessIds();
                    var hiddenCount = WindowHelper.HideAll(processIds);
                    Logger.Info($"'{_expandedStartPath}': checked PIDs [{string.Join(',', processIds)}], hid {hiddenCount} window(s).");

                    await Task.Delay(DelayBetweenChecking);
                }
                while (DateTime.UtcNow < deadline);
            }
            else if (Minimize)
            {
                await Task.Delay(StartupDelay);

                if (!process.HasExited)
                    WindowHelper.Minimize(process.MainWindowHandle);

                var otherProcesses = GetProcesses();
                otherProcesses.ForEach(p => WindowHelper.Minimize(p.MainWindowHandle));
                otherProcesses.ForEach(p => p.Dispose());
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed while settling '{_expandedStartPath}'", ex);
        }
        finally
        {
            process.Dispose();
            _process = null;
        }
    }

    private List<Process> GetProcesses()
    {
        List<Process> matchingProcesses = [.. GetProcessesFrom(_expandedStartPath)];
        if (_expandedRunningPath.HasValue())
            matchingProcesses.AddRange(GetProcessesFrom(_expandedRunningPath));

        return matchingProcesses;
    }

    private HashSet<int> GetMatchingProcessIds()
    {
        var processes = GetProcesses();
        HashSet<int> ids = [.. processes.Select(p => p.Id)];
        processes.ForEach(p => p.Dispose());

        if (_process is { HasExited: false })
            ids.Add(_process.Id);

        return ids;
    }

    private static Process[] GetProcessesFrom(string path) =>
        Process.GetProcessesByName(Path.GetFileNameWithoutExtension(path));

    private static string ExpandEnvironmentVariables(string value)
    {
        if (value.HasValue())
            value = Environment.ExpandEnvironmentVariables(value);

        return value;
    }

    private static bool CheckIfRunning(string path)
    {
        if (!path.HasValue()) return false;

        var processes = Process.GetProcessesByName(Path.GetFileNameWithoutExtension(path));
        processes.ForEach(p => p.Dispose());

        return processes.Length != 0;
    }
}
