using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using static ComputerUse.NativeMethods;
using System.Windows.Automation;

namespace ComputerUse;

public class AccessibilityTreeWalker
{
    private readonly StatusReporter _statusReporter;

    public AccessibilityTreeWalker(StatusReporter statusReporter)
    {
        _statusReporter = statusReporter;
    }

    public string GetAccessibilityTree(IntPtr windowHandle)
    {
        try
        {
            var rootElement = AutomationElement.FromHandle(windowHandle);
            if (rootElement == null)
                return "• AutomationElement not available";

            var result = new StringBuilder();
            result.AppendLine("**Accessibility Tree (UI Automation):**");

            WalkUITree(rootElement, result, 0, 4);
            return result.ToString();
        }
        catch (Exception ex)
        {
            return $"• Error getting accessibility tree: {ex.Message}";
        }
    }

    private void WalkUITree(AutomationElement element, StringBuilder builder, int depth, int maxDepth)
    {
        if (element == null || depth > maxDepth)
            return;

        var indent = new string(' ', depth * 2);

        string name = element.Current.Name;
        var controlType = element.Current.ControlType;
        string controlTypeName = controlType?.ProgrammaticName?.Replace("ControlType.", "") ?? "Unknown";

        string displayText = !string.IsNullOrEmpty(name) ? $"'{name}' {controlTypeName}" : controlTypeName;
        builder.AppendLine($"{indent}• {displayText}");

        // If bounding rectangle is valid, add zoom path
        var rect = element.Current.BoundingRectangle;
        if (!rect.IsEmpty && rect.Width > 0 && rect.Height > 0)
        {
            var screenRect = new Rectangle((int)rect.X, (int)rect.Y, (int)rect.Width, (int)rect.Height);
            var screenSize = Screen.PrimaryScreen?.Bounds.Size ?? Size.Empty;
            if (!screenSize.IsEmpty)
            {
                var zoomPath = ZoomPath.ForTarget(screenRect, screenSize);
                if (zoomPath.Coords.Count > 0)
                {
                    builder.AppendLine($"{indent}  📍 Zoom path: {string.Join(',', zoomPath.Coords.Select(c => c.ToString()))}");
                }
            }
        }

        // Iterate children
        var walker = TreeWalker.ControlViewWalker;
        var child = walker.GetFirstChild(element);
        while (child != null)
        {
            WalkUITree(child, builder, depth + 1, maxDepth);
            child = walker.GetNextSibling(child);
        }
    }
}
