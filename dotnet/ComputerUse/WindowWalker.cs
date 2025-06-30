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
    public WindowInfo? GetFocusedWindow()
    {
        var foregroundWindow = NativeMethods.GetForegroundWindow();
        if (foregroundWindow == IntPtr.Zero)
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
        var windows = new List<WindowInfo>();
        var foregroundWindow = NativeMethods.GetForegroundWindow();

        NativeMethods.EnumWindows(
            (hWnd, lParam) =>
            {
                // Skip if not visible
                if (!NativeMethods.IsWindowVisible(hWnd))
                    return true;

                // Skip if this is the foreground window
                if (hWnd == foregroundWindow)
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
