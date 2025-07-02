using System.Diagnostics;
using System.Text;

namespace ComputerUse;

public class WindowInfo
{
    public IntPtr Handle { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public string ProcessImageName { get; set; } = string.Empty;
    public bool IsFocused { get; set; }
}

public class WindowWalker
{
    private static bool IsComputerUseWindow(IntPtr hWnd)
    {
        var processImageName = GetProcessImageName(hWnd);
        return string.Equals(processImageName, "ComputerUse.exe", StringComparison.OrdinalIgnoreCase);
    }

    public WindowInfo? GetFocusedWindow()
    {
        var foregroundWindow = NativeMethods.GetForegroundWindow();
        if (foregroundWindow == IntPtr.Zero)
            return null;

        // If the foreground window is a ComputerUse window, treat the topmost non-ComputerUse window as focused
        if (IsComputerUseWindow(foregroundWindow))
        {
            var unfocusedWindows = GetUnfocusedWindowsInternal(foregroundWindow, includeComputerUse: false);
            if (unfocusedWindows.Count > 0)
            {
                // Return the first (topmost) non-ComputerUse window as the "focused" window
                var topWindow = unfocusedWindows[0];
                topWindow.IsFocused = true;
                return topWindow;
            }
            return null;
        }

        // Check if this is a ComputerUse window (shouldn't happen due to above check, but be safe)
        if (IsComputerUseWindow(foregroundWindow))
            return null;

        var title = GetWindowTitle(foregroundWindow);
        if (string.IsNullOrEmpty(title))
            return null;

        return new WindowInfo
        {
            Handle = foregroundWindow,
            Title = title,
            ClassName = GetWindowClassName(foregroundWindow),
            ProcessImageName = GetProcessImageName(foregroundWindow),
            IsFocused = true,
        };
    }

    public List<WindowInfo> GetUnfocusedWindows()
    {
        var foregroundWindow = NativeMethods.GetForegroundWindow();
        return GetUnfocusedWindowsInternal(foregroundWindow, includeComputerUse: false);
    }

    private static List<WindowInfo> GetUnfocusedWindowsInternal(IntPtr foregroundWindow, bool includeComputerUse)
    {
        var windows = new List<WindowInfo>();

        NativeMethods.EnumWindows(
            (hWnd, lParam) =>
            {
                // Skip if not visible
                if (!NativeMethods.IsWindowVisible(hWnd))
                    return true;

                // Skip if this is the foreground window
                if (hWnd == foregroundWindow)
                    return true;

                // Skip ComputerUse windows unless explicitly requested
                if (!includeComputerUse && IsComputerUseWindow(hWnd))
                    return true;

                var title = GetWindowTitle(hWnd);
                if (!string.IsNullOrEmpty(title))
                {
                    windows.Add(
                        new WindowInfo
                        {
                            Handle = hWnd,
                            Title = title,
                            ClassName = GetWindowClassName(hWnd),
                            ProcessImageName = GetProcessImageName(hWnd),
                            IsFocused = false,
                        }
                    );
                }

                return true; // Continue enumeration
            },
            IntPtr.Zero
        );

        return windows;
    }

    public bool FocusWindow(IntPtr hWnd)
    {
        try
        {
            // Bring the window to the foreground
            return NativeMethods.SetForegroundWindow(hWnd);
        }
        catch
        {
            return false;
        }
    }

    private static string GetWindowTitle(IntPtr hWnd)
    {
        var length = NativeMethods.GetWindowTextLength(hWnd);
        if (length == 0)
            return string.Empty;

        var builder = new StringBuilder(length + 1);
        NativeMethods.GetWindowText(hWnd, builder, builder.Capacity);
        return builder.ToString();
    }

    private static string GetWindowClassName(IntPtr hWnd)
    {
        var builder = new StringBuilder(256);
        var result = NativeMethods.GetClassName(hWnd, builder, builder.Capacity);
        return result > 0 ? builder.ToString() : string.Empty;
    }

    private static string GetProcessImageName(IntPtr hWnd)
    {
        try
        {
            // Get process ID from window handle
            NativeMethods.GetWindowThreadProcessId(hWnd, out uint processId);

            // Open process handle
            var processHandle = NativeMethods.OpenProcess(
                NativeMethods.PROCESS_QUERY_LIMITED_INFORMATION,
                false,
                processId
            );
            if (processHandle == IntPtr.Zero)
                return string.Empty;

            try
            {
                // Get full process image name
                var builder = new StringBuilder(1024);
                uint size = (uint)builder.Capacity;
                var result = NativeMethods.QueryFullProcessImageName(processHandle, 0, builder, ref size);

                if (result != 0)
                {
                    var fullPath = builder.ToString();
                    // Return just the filename without the full path
                    return Path.GetFileName(fullPath);
                }
            }
            finally
            {
                NativeMethods.CloseHandle(processHandle);
            }
        }
        catch
        {
            // Ignore errors - some processes may not be accessible
        }

        return string.Empty;
    }
}
