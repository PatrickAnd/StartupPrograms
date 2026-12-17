using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Avalonia.Controls;

namespace Startup_Programs.Helpers;

/// <summary>Windows-only native window helpers used for minimizing and hiding launched programs' windows.</summary>
internal static partial class WindowHelper
{
    private const string DllName = "user32.dll";

    private const int SwHide = 0;
    private const int SwMinimize = 6;
    private const int SwRestore = 9;

    [LibraryImport(DllName, EntryPoint = nameof(GetForegroundWindow))]
    private static partial IntPtr GetForegroundWindow();

    [LibraryImport(DllName, EntryPoint = nameof(GetWindowThreadProcessId))]
    private static partial uint GetWindowThreadProcessId(IntPtr hWnd, IntPtr lpdwProcessId);

    [LibraryImport(DllName, EntryPoint = nameof(GetWindowThreadProcessId))]
    private static partial uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

    [LibraryImport(DllName, EntryPoint = nameof(IsWindowVisible))]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool IsWindowVisible(IntPtr hWnd);

    /// <summary>
    /// EnumWindows takes a callback, which the source-generated LibraryImport marshaller doesn't support
    /// as cleanly as classic DllImport, so this one function uses the older style.
    /// </summary>
    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

#pragma warning disable SYSLIB1054 // LibraryImport doesn't cleanly marshal a managed delegate parameter; see comment above.
    [DllImport(DllName)]
    private static extern bool EnumWindows(EnumWindowsProc enumProc, IntPtr lParam);
#pragma warning restore SYSLIB1054

    [LibraryImport("kernel32.dll", EntryPoint = nameof(GetCurrentThreadId))]
    private static partial uint GetCurrentThreadId();

    [LibraryImport(DllName, EntryPoint = nameof(AttachThreadInput))]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool AttachThreadInput(uint idAttach, uint idAttachTo, [MarshalAs(UnmanagedType.Bool)] bool fAttach);

    [LibraryImport(DllName, EntryPoint = nameof(SetForegroundWindow))]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetForegroundWindow(IntPtr hWnd);

    [LibraryImport(DllName, EntryPoint = nameof(BringWindowToTop))]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool BringWindowToTop(IntPtr hWnd);

    [LibraryImport(DllName, EntryPoint = nameof(ShowWindow))]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [LibraryImport(DllName, EntryPoint = nameof(AllowSetForegroundWindow))]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool AllowSetForegroundWindow(uint dwProcessId);

    public static bool Minimize(nint windowHandle) => ShowWindow(windowHandle, SwMinimize);

    public static bool AllowForeground(int processId) => AllowSetForegroundWindow((uint)processId);

    public static bool Hide(nint windowHandle) => ShowWindow(windowHandle, SwHide);

    public static IReadOnlyList<IntPtr> GetVisibleTopLevelWindows(IReadOnlySet<int> processIds)
    {
        var handles = new List<IntPtr>();

        EnumWindows((hWnd, _) =>
        {
            GetWindowThreadProcessId(hWnd, out var pid);
            if (processIds.Contains((int)pid) && IsWindowVisible(hWnd))
                handles.Add(hWnd);

            return true;
        }, IntPtr.Zero);

        return handles;
    }

    public static int HideAll(IReadOnlySet<int> processIds)
    {
        var handles = GetVisibleTopLevelWindows(processIds);
        handles.ForEach(h => Hide(h));

        return handles.Count;
    }

    public static void ForceForeground(Window window)
    {
        var hwnd = window.TryGetPlatformHandle()?.Handle ?? IntPtr.Zero;
        if (hwnd == IntPtr.Zero)
            return;

        var foregroundWindow = GetForegroundWindow();
        var foregroundThreadId = GetWindowThreadProcessId(foregroundWindow, IntPtr.Zero);
        var currentThreadId = GetCurrentThreadId();
        var attached = foregroundThreadId != currentThreadId && AttachThreadInput(currentThreadId, foregroundThreadId, true);

        try
        {
            // The minimize/restore round-trip forces Windows to treat this as a fresh activation.
            ShowWindow(hwnd, SwMinimize);
            ShowWindow(hwnd, SwRestore);
            _ = SetForegroundWindow(hwnd);
            _ = BringWindowToTop(hwnd);
        }
        finally
        {
            if (attached)
                AttachThreadInput(currentThreadId, foregroundThreadId, false);
        }
    }
}
