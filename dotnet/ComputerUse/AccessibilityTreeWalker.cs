using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using static ComputerUse.NativeMethods;

namespace ComputerUse;

public class AccessibilityTreeWalker
{
    private readonly StatusReporter _statusReporter;
    private IUIAutomation? _automation;

    public AccessibilityTreeWalker(StatusReporter statusReporter)
    {
        _statusReporter = statusReporter;
    }

    public string GetAccessibilityTree(IntPtr windowHandle)
    {
        try
        {
            InitializeUIAutomation();
            if (_automation == null)
            {
                return "• UI Automation not available";
            }

            // Get the UI element for the window
            var hr = _automation.ElementFromHandle(windowHandle, out IntPtr windowElement);
            if (hr != 0 || windowElement == IntPtr.Zero)
            {
                return "• Window element not found in UI Automation tree";
            }

            var result = new StringBuilder();
            result.AppendLine("**Accessibility Tree (UI Automation):**");

            try
            {
                // Walk the tree starting from the window element
                WalkUITree(windowElement, result, 0);
            }
            catch (Exception ex)
            {
                result.AppendLine($"• Error walking UI tree: {ex.Message}");
            }
            finally
            {
                // Release the window element COM reference
                if (windowElement != IntPtr.Zero)
                {
                    Marshal.Release(windowElement);
                }
            }

            return result.ToString();
        }
        catch (Exception ex)
        {
            return $"• Error getting accessibility tree: {ex.Message}";
        }
    }

    private void InitializeUIAutomation()
    {
        if (_automation != null)
            return;

        try
        {
            var automationType = Type.GetTypeFromCLSID(CLSID_CUIAutomation);
            if (automationType != null)
            {
                var automationObject = Activator.CreateInstance(automationType);
                _automation = automationObject as IUIAutomation;
            }
        }
        catch (Exception ex)
        {
            _statusReporter.Report($"Failed to initialize UI Automation: {ex.Message}");
        }
    }

    private void WalkUITree(IntPtr element, StringBuilder result, int depth, int maxDepth = 5)
    {
        if (element == IntPtr.Zero || depth > maxDepth || _automation == null)
            return;

        try
        {
            var elementInfo = GetElementInfo(element);
            var indent = new string(' ', depth * 2);

            // Add the element information to the result
            result.AppendLine($"{indent}• {elementInfo.DisplayText}");

            // Add zoom path if we have valid bounds
            if (elementInfo.HasValidBounds)
            {
                try
                {
                    // Get the primary screen size for zoom path calculation
                    var primaryScreen = Screen.PrimaryScreen;
                    if (primaryScreen != null)
                    {
                        var screenSize = primaryScreen.Bounds.Size;
                        var zoomPath = ZoomPath.ForTarget(elementInfo.BoundingRectangle, screenSize);
                        if (zoomPath.Coords.Count > 0)
                        {
                            result.AppendLine(
                                $"{indent}  📍 Zoom path: {string.Join(",", zoomPath.Coords.Select(c => c.ToString()))}"
                            );
                        }
                    }
                }
                catch (Exception ex)
                {
                    // ZoomPath calculation might fail, but we don't want to stop the whole tree walk
                    _statusReporter.Report($"Failed to calculate zoom path: {ex.Message}");
                }
            }

            // Get the tree walker for control view (most useful for automation)
            var hr = _automation.get_ControlViewWalker(out IntPtr walker);
            if (hr != 0 || walker == IntPtr.Zero)
                return;

            try
            {
                var treeWalker = Marshal.GetObjectForIUnknown(walker) as IUIAutomationTreeWalker;
                if (treeWalker == null)
                    return;

                // Walk through all child elements
                hr = treeWalker.GetFirstChildElement(element, out IntPtr childElement);
                if (hr == 0 && childElement != IntPtr.Zero)
                {
                    while (childElement != IntPtr.Zero)
                    {
                        // Recursively walk the child
                        WalkUITree(childElement, result, depth + 1, maxDepth);

                        // Get the next sibling
                        var nextSibling = IntPtr.Zero;
                        hr = treeWalker.GetNextSiblingElement(childElement, out nextSibling);

                        // Release current child
                        Marshal.Release(childElement);

                        if (hr != 0)
                            break;

                        childElement = nextSibling;
                    }
                }
            }
            finally
            {
                if (walker != IntPtr.Zero)
                {
                    Marshal.Release(walker);
                }
            }
        }
        catch (Exception ex)
        {
            var indent = new string(' ', depth * 2);
            result.AppendLine($"{indent}• Error processing element: {ex.Message}");
        }
    }

    private ElementInfo GetElementInfo(IntPtr element)
    {
        if (element == IntPtr.Zero)
        {
            return new ElementInfo { DisplayText = "[null element]", HasValidBounds = false };
        }

        try
        {
            var uiElement = Marshal.GetObjectForIUnknown(element) as IUIAutomationElement;
            if (uiElement == null)
            {
                return new ElementInfo { DisplayText = "[invalid element]", HasValidBounds = false };
            }

            // Get element properties
            var name = GetElementProperty(
                () =>
                {
                    uiElement.get_CurrentName(out string val);
                    return val;
                },
                ""
            );
            var controlType = GetElementProperty(
                () =>
                {
                    uiElement.get_CurrentControlType(out int val);
                    return val;
                },
                0
            );
            var localizedControlType = GetElementProperty(
                () =>
                {
                    uiElement.get_CurrentLocalizedControlType(out string val);
                    return val;
                },
                ""
            );
            var className = GetElementProperty(
                () =>
                {
                    uiElement.get_CurrentClassName(out string val);
                    return val;
                },
                ""
            );
            var automationId = GetElementProperty(
                () =>
                {
                    uiElement.get_CurrentAutomationId(out string val);
                    return val;
                },
                ""
            );
            var isEnabled = GetElementProperty(
                () =>
                {
                    uiElement.get_CurrentIsEnabled(out bool val);
                    return val;
                },
                false
            );
            var isOffscreen = GetElementProperty(
                () =>
                {
                    uiElement.get_CurrentIsOffscreen(out bool val);
                    return val;
                },
                true
            );

            // Get bounding rectangle
            var boundingRect = GetElementProperty(
                () =>
                {
                    uiElement.get_CurrentBoundingRectangle(out RECT val);
                    return new Rectangle(val.left, val.top, val.right - val.left, val.bottom - val.top);
                },
                Rectangle.Empty
            );

            // Build display text
            var displayParts = new List<string>();

            if (!string.IsNullOrEmpty(name))
                displayParts.Add($"'{name}'");

            if (!string.IsNullOrEmpty(localizedControlType))
                displayParts.Add(localizedControlType);
            else if (controlType != 0)
                displayParts.Add(GetControlTypeName(controlType));

            if (!string.IsNullOrEmpty(className))
                displayParts.Add($"[{className}]");

            if (!string.IsNullOrEmpty(automationId))
                displayParts.Add($"#{automationId}");

            // Add state information
            var stateInfo = new List<string>();
            if (!isEnabled)
                stateInfo.Add("disabled");
            if (isOffscreen)
                stateInfo.Add("offscreen");

            if (stateInfo.Count > 0)
                displayParts.Add($"({string.Join(", ", stateInfo)})");

            var displayText = displayParts.Count > 0 ? string.Join(" ", displayParts) : "[unnamed element]";

            // Check if bounds are valid (not empty and not negative)
            var hasValidBounds =
                !boundingRect.IsEmpty && boundingRect.Width > 0 && boundingRect.Height > 0 && !isOffscreen;

            return new ElementInfo
            {
                DisplayText = displayText,
                HasValidBounds = hasValidBounds,
                BoundingRectangle = boundingRect,
            };
        }
        catch (Exception ex)
        {
            return new ElementInfo
            {
                DisplayText = $"[error getting element info: {ex.Message}]",
                HasValidBounds = false,
            };
        }
    }

    private T GetElementProperty<T>(Func<T> getter, T defaultValue)
    {
        try
        {
            return getter();
        }
        catch
        {
            return defaultValue;
        }
    }

    private string GetControlTypeName(int controlTypeId)
    {
        return controlTypeId switch
        {
            UIA_ControlTypeIds.UIA_ButtonControlTypeId => "Button",
            UIA_ControlTypeIds.UIA_CalendarControlTypeId => "Calendar",
            UIA_ControlTypeIds.UIA_CheckBoxControlTypeId => "CheckBox",
            UIA_ControlTypeIds.UIA_ComboBoxControlTypeId => "ComboBox",
            UIA_ControlTypeIds.UIA_EditControlTypeId => "Edit",
            UIA_ControlTypeIds.UIA_HyperlinkControlTypeId => "Hyperlink",
            UIA_ControlTypeIds.UIA_ImageControlTypeId => "Image",
            UIA_ControlTypeIds.UIA_ListItemControlTypeId => "ListItem",
            UIA_ControlTypeIds.UIA_ListControlTypeId => "List",
            UIA_ControlTypeIds.UIA_MenuControlTypeId => "Menu",
            UIA_ControlTypeIds.UIA_MenuBarControlTypeId => "MenuBar",
            UIA_ControlTypeIds.UIA_MenuItemControlTypeId => "MenuItem",
            UIA_ControlTypeIds.UIA_ProgressBarControlTypeId => "ProgressBar",
            UIA_ControlTypeIds.UIA_RadioButtonControlTypeId => "RadioButton",
            UIA_ControlTypeIds.UIA_ScrollBarControlTypeId => "ScrollBar",
            UIA_ControlTypeIds.UIA_SliderControlTypeId => "Slider",
            UIA_ControlTypeIds.UIA_SpinnerControlTypeId => "Spinner",
            UIA_ControlTypeIds.UIA_StatusBarControlTypeId => "StatusBar",
            UIA_ControlTypeIds.UIA_TabControlTypeId => "Tab",
            UIA_ControlTypeIds.UIA_TabItemControlTypeId => "TabItem",
            UIA_ControlTypeIds.UIA_TextControlTypeId => "Text",
            UIA_ControlTypeIds.UIA_ToolBarControlTypeId => "ToolBar",
            UIA_ControlTypeIds.UIA_ToolTipControlTypeId => "ToolTip",
            UIA_ControlTypeIds.UIA_TreeControlTypeId => "Tree",
            UIA_ControlTypeIds.UIA_TreeItemControlTypeId => "TreeItem",
            UIA_ControlTypeIds.UIA_CustomControlTypeId => "Custom",
            UIA_ControlTypeIds.UIA_GroupControlTypeId => "Group",
            UIA_ControlTypeIds.UIA_ThumbControlTypeId => "Thumb",
            UIA_ControlTypeIds.UIA_DataGridControlTypeId => "DataGrid",
            UIA_ControlTypeIds.UIA_DataItemControlTypeId => "DataItem",
            UIA_ControlTypeIds.UIA_DocumentControlTypeId => "Document",
            UIA_ControlTypeIds.UIA_SplitButtonControlTypeId => "SplitButton",
            UIA_ControlTypeIds.UIA_WindowControlTypeId => "Window",
            UIA_ControlTypeIds.UIA_PaneControlTypeId => "Pane",
            UIA_ControlTypeIds.UIA_HeaderControlTypeId => "Header",
            UIA_ControlTypeIds.UIA_HeaderItemControlTypeId => "HeaderItem",
            UIA_ControlTypeIds.UIA_TableControlTypeId => "Table",
            UIA_ControlTypeIds.UIA_TitleBarControlTypeId => "TitleBar",
            UIA_ControlTypeIds.UIA_SeparatorControlTypeId => "Separator",
            UIA_ControlTypeIds.UIA_SemanticZoomControlTypeId => "SemanticZoom",
            UIA_ControlTypeIds.UIA_AppBarControlTypeId => "AppBar",
            _ => $"Unknown({controlTypeId})",
        };
    }

    private record ElementInfo
    {
        public required string DisplayText { get; init; }
        public required bool HasValidBounds { get; init; }
        public Rectangle BoundingRectangle { get; init; } = Rectangle.Empty;
    }
}
