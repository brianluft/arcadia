using System.Runtime.InteropServices;
using System.Text;

namespace ComputerUse;

internal static class NativeMethods
{
    // Cursor-related structures and constants
    [StructLayout(LayoutKind.Sequential)]
    public struct POINT
    {
        public int x;
        public int y;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct CURSORINFO
    {
        public int cbSize;
        public int flags;
        public IntPtr hCursor;
        public POINT ptScreenPos;
    }

    public const int CURSOR_SHOWING = 0x00000001;

    // Mouse button constants
    public const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
    public const uint MOUSEEVENTF_LEFTUP = 0x0004;
    public const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
    public const uint MOUSEEVENTF_RIGHTUP = 0x0010;
    public const uint MOUSEEVENTF_MIDDLEDOWN = 0x0020;
    public const uint MOUSEEVENTF_MIDDLEUP = 0x0040;
    public const uint MOUSEEVENTF_ABSOLUTE = 0x8000;

    // Keyboard event constants
    public const uint KEYEVENTF_KEYUP = 0x0002;

    // Process access constants
    public const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;

    // Cursor functions
    [DllImport("user32.dll")]
    public static extern bool GetCursorInfo(out CURSORINFO pci);

    [DllImport("user32.dll")]
    public static extern bool DrawIcon(IntPtr hDC, int X, int Y, IntPtr hIcon);

    // Mouse functions
    [DllImport("user32.dll")]
    public static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, UIntPtr dwExtraInfo);

    [DllImport("user32.dll")]
    public static extern bool SetCursorPos(int x, int y);

    // Keyboard functions
    [DllImport("user32.dll")]
    public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

    // Window enumeration functions
    public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")]
    public static extern bool EnumWindows(EnumWindowsProc enumProc, IntPtr lParam);

    [DllImport("user32.dll")]
    public static extern bool IsWindowVisible(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    public static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

    [DllImport("user32.dll")]
    public static extern int GetWindowTextLength(IntPtr hWnd);

    // Window class name functions
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

    // Process functions
    [DllImport("user32.dll")]
    public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

    [DllImport("kernel32.dll")]
    public static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, uint dwProcessId);

    [DllImport("kernel32.dll")]
    public static extern bool CloseHandle(IntPtr hObject);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    public static extern uint QueryFullProcessImageName(
        IntPtr hProcess,
        uint dwFlags,
        StringBuilder lpExeName,
        ref uint lpdwSize
    );

    // UI Automation COM interfaces and types
    [ComImport]
    [Guid("30cbe57d-d9d0-452a-ab13-7ac5ac4825ee")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IUIAutomation
    {
        // Element retrieval methods
        int CompareElements(IntPtr el1, IntPtr el2, out bool areSame);
        int CompareRuntimeIds(IntPtr runtimeId1, IntPtr runtimeId2, out bool areSame);
        int GetRootElement(out IntPtr root);
        int ElementFromHandle(IntPtr hwnd, out IntPtr element);
        int ElementFromPoint(POINT pt, out IntPtr element);
        int GetFocusedElement(out IntPtr element);

        // TreeWalker properties
        int get_RawViewWalker(out IntPtr walker);
        int get_ControlViewWalker(out IntPtr walker);
        int get_ContentViewWalker(out IntPtr walker);

        // Condition creation methods
        int CreateTrueCondition(out IntPtr condition);
        int CreateFalseCondition(out IntPtr condition);
        int CreatePropertyCondition(int propertyId, object value, out IntPtr condition);
        int CreateTreeWalker(IntPtr condition, out IntPtr walker);

        // Additional methods omitted for brevity - we'll add them as needed
    }

    [ComImport]
    [Guid("d22108aa-8ac5-49a5-837b-37bbb3d7591e")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IUIAutomationElement
    {
        // Property methods
        int SetFocus();
        int get_RuntimeId(out IntPtr runtimeIdArray);
        int FindFirst(TreeScope scope, IntPtr condition, out IntPtr found);
        int FindAll(TreeScope scope, IntPtr condition, out IntPtr found);
        int FindFirstBuildCache(TreeScope scope, IntPtr condition, IntPtr cacheRequest, out IntPtr found);
        int FindAllBuildCache(TreeScope scope, IntPtr condition, IntPtr cacheRequest, out IntPtr found);
        int BuildUpdatedCache(IntPtr cacheRequest, out IntPtr updatedElement);

        // Current properties
        int get_CurrentProcessId(out int retVal);
        int get_CurrentControlType(out int retVal);
        int get_CurrentLocalizedControlType([MarshalAs(UnmanagedType.BStr)] out string retVal);
        int get_CurrentName([MarshalAs(UnmanagedType.BStr)] out string retVal);
        int get_CurrentAcceleratorKey([MarshalAs(UnmanagedType.BStr)] out string retVal);
        int get_CurrentAccessKey([MarshalAs(UnmanagedType.BStr)] out string retVal);
        int get_CurrentHasKeyboardFocus(out bool retVal);
        int get_CurrentIsKeyboardFocusable(out bool retVal);
        int get_CurrentIsEnabled(out bool retVal);
        int get_CurrentAutomationId([MarshalAs(UnmanagedType.BStr)] out string retVal);
        int get_CurrentClassName([MarshalAs(UnmanagedType.BStr)] out string retVal);
        int get_CurrentHelpText([MarshalAs(UnmanagedType.BStr)] out string retVal);
        int get_CurrentClickablePoint(out POINT retVal);
        int get_CurrentCulture(out int retVal);
        int get_CurrentIsControlElement(out bool retVal);
        int get_CurrentIsContentElement(out bool retVal);
        int get_CurrentIsPassword(out bool retVal);
        int get_CurrentNativeWindowHandle(out IntPtr retVal);
        int get_CurrentItemType([MarshalAs(UnmanagedType.BStr)] out string retVal);
        int get_CurrentIsOffscreen(out bool retVal);
        int get_CurrentOrientation(out int retVal);
        int get_CurrentFrameworkId(out string retVal);
        int get_CurrentIsRequiredForForm(out bool retVal);
        int get_CurrentItemStatus([MarshalAs(UnmanagedType.BStr)] out string retVal);
        int get_CurrentBoundingRectangle(out RECT retVal);
        int get_CurrentLabeledBy(out IntPtr retVal);
        int get_CurrentAriaRole([MarshalAs(UnmanagedType.BStr)] out string retVal);
        int get_CurrentAriaProperties([MarshalAs(UnmanagedType.BStr)] out string retVal);
        int get_CurrentIsDataValidForForm(out bool retVal);
        int get_CurrentControllerFor(out IntPtr retVal);
        int get_CurrentDescribedBy(out IntPtr retVal);
        int get_CurrentFlowsTo(out IntPtr retVal);
        int get_CurrentProviderDescription([MarshalAs(UnmanagedType.BStr)] out string retVal);

        // More methods...
    }

    [ComImport]
    [Guid("4042c624-389c-4afc-a630-9df854a541fc")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IUIAutomationTreeWalker
    {
        int GetParentElement(IntPtr element, out IntPtr parent);
        int GetFirstChildElement(IntPtr element, out IntPtr first);
        int GetLastChildElement(IntPtr element, out IntPtr last);
        int GetNextSiblingElement(IntPtr element, out IntPtr next);
        int GetPreviousSiblingElement(IntPtr element, out IntPtr previous);
        int NormalizeElement(IntPtr element, out IntPtr normalized);

        // Cached versions
        int GetParentElementBuildCache(IntPtr element, IntPtr cacheRequest, out IntPtr parent);
        int GetFirstChildElementBuildCache(IntPtr element, IntPtr cacheRequest, out IntPtr first);
        int GetLastChildElementBuildCache(IntPtr element, IntPtr cacheRequest, out IntPtr last);
        int GetNextSiblingElementBuildCache(IntPtr element, IntPtr cacheRequest, out IntPtr next);
        int GetPreviousSiblingElementBuildCache(IntPtr element, IntPtr cacheRequest, out IntPtr previous);
        int NormalizeElementBuildCache(IntPtr element, IntPtr cacheRequest, out IntPtr normalized);

        // Condition property
        int get_Condition(out IntPtr condition);
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct RECT
    {
        public int left;
        public int top;
        public int right;
        public int bottom;
    }

    public enum TreeScope
    {
        TreeScope_Element = 0x1,
        TreeScope_Children = 0x2,
        TreeScope_Descendants = 0x4,
        TreeScope_Parent = 0x8,
        TreeScope_Ancestors = 0x10,
        TreeScope_Subtree = TreeScope_Element | TreeScope_Descendants,
    }

    // UI Automation Control Type IDs
    public static class UIA_ControlTypeIds
    {
        public const int UIA_ButtonControlTypeId = 50000;
        public const int UIA_CalendarControlTypeId = 50001;
        public const int UIA_CheckBoxControlTypeId = 50002;
        public const int UIA_ComboBoxControlTypeId = 50003;
        public const int UIA_EditControlTypeId = 50004;
        public const int UIA_HyperlinkControlTypeId = 50005;
        public const int UIA_ImageControlTypeId = 50006;
        public const int UIA_ListItemControlTypeId = 50007;
        public const int UIA_ListControlTypeId = 50008;
        public const int UIA_MenuControlTypeId = 50009;
        public const int UIA_MenuBarControlTypeId = 50010;
        public const int UIA_MenuItemControlTypeId = 50011;
        public const int UIA_ProgressBarControlTypeId = 50012;
        public const int UIA_RadioButtonControlTypeId = 50013;
        public const int UIA_ScrollBarControlTypeId = 50014;
        public const int UIA_SliderControlTypeId = 50015;
        public const int UIA_SpinnerControlTypeId = 50016;
        public const int UIA_StatusBarControlTypeId = 50017;
        public const int UIA_TabControlTypeId = 50018;
        public const int UIA_TabItemControlTypeId = 50019;
        public const int UIA_TextControlTypeId = 50020;
        public const int UIA_ToolBarControlTypeId = 50021;
        public const int UIA_ToolTipControlTypeId = 50022;
        public const int UIA_TreeControlTypeId = 50023;
        public const int UIA_TreeItemControlTypeId = 50024;
        public const int UIA_CustomControlTypeId = 50025;
        public const int UIA_GroupControlTypeId = 50026;
        public const int UIA_ThumbControlTypeId = 50027;
        public const int UIA_DataGridControlTypeId = 50028;
        public const int UIA_DataItemControlTypeId = 50029;
        public const int UIA_DocumentControlTypeId = 50030;
        public const int UIA_SplitButtonControlTypeId = 50031;
        public const int UIA_WindowControlTypeId = 50032;
        public const int UIA_PaneControlTypeId = 50033;
        public const int UIA_HeaderControlTypeId = 50034;
        public const int UIA_HeaderItemControlTypeId = 50035;
        public const int UIA_TableControlTypeId = 50036;
        public const int UIA_TitleBarControlTypeId = 50037;
        public const int UIA_SeparatorControlTypeId = 50038;
        public const int UIA_SemanticZoomControlTypeId = 50039;
        public const int UIA_AppBarControlTypeId = 50040;
    }

    // CUIAutomation CoClass GUID
    public static readonly Guid CLSID_CUIAutomation = new("ff48dba4-60ef-4201-aa87-54103eef594e");
}
