using System.Drawing;
using System.Text;
using System.Windows.Automation;
using System.Windows.Forms;

namespace ComputerUse;

public class AccessibilityTreeWalker
{
    private readonly StatusReporter _statusReporter;

    public AccessibilityTreeWalker(StatusReporter statusReporter)
    {
        _statusReporter = statusReporter;
    }

    public string GetAccessibilityTree(IntPtr windowHandle, List<Coord> currentZoomPath)
    {
        try
        {
            var rootElement = AutomationElement.FromHandle(windowHandle);
            if (rootElement == null)
                return "• AutomationElement not available for this window";

            var result = new StringBuilder();
            result.AppendLine("**Accessibility Tree (UI Automation):**");

            WalkUITree(rootElement, result, 0, maxDepth: 4, currentZoomPath);
            return result.ToString();
        }
        catch (Exception ex)
        {
            return $"• Error getting accessibility tree: {ex.Message}";
        }
    }

    private void WalkUITree(
        AutomationElement element,
        StringBuilder result,
        int depth,
        int maxDepth,
        List<Coord> currentZoomPath
    )
    {
        if (element == null || depth > maxDepth)
            return;

        try
        {
            var indent = new string(' ', depth * 2);

            // Get element properties safely
            string name = GetSafeProperty(() => element.Current.Name, "");
            var controlType = GetSafeProperty(() => element.Current.ControlType, null);
            string controlTypeName = controlType?.ProgrammaticName?.Replace("ControlType.", "") ?? "Unknown";
            string automationId = GetSafeProperty(() => element.Current.AutomationId, "");
            bool isEnabled = GetSafeProperty(() => element.Current.IsEnabled, true);
            bool isOffscreen = GetSafeProperty(() => element.Current.IsOffscreen, true);

            // Build display text
            var displayParts = new List<string>();

            if (!string.IsNullOrEmpty(name))
                displayParts.Add($"'{name}'");

            displayParts.Add(controlTypeName);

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

            var displayText = string.Join(" ", displayParts);
            result.AppendLine($"{indent}• {displayText}");

            // Try to get bounding rectangle and add zoom path
            try
            {
                var rect = element.Current.BoundingRectangle;
                if (!rect.IsEmpty && rect.Width > 0 && rect.Height > 0 && !isOffscreen)
                {
                    var screenRect = new Rectangle((int)rect.X, (int)rect.Y, (int)rect.Width, (int)rect.Height);
                    var screenSize = Screen.PrimaryScreen?.Bounds.Size ?? Size.Empty;
                    if (!screenSize.IsEmpty)
                    {
                        var absoluteZoomPath = ZoomPath.ForTarget(screenRect, screenSize);
                        if (absoluteZoomPath.Coords.Count > 0)
                        {
                            var relativeZoomSteps = ZoomPath.GetRelativeZoomSteps(currentZoomPath, absoluteZoomPath);
                            result.AppendLine($"{indent}  📍 Zoom steps: {relativeZoomSteps}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Bounding rectangle might fail, but don't stop the tree walk
                _statusReporter.Report($"Failed to get bounding rectangle: {ex.Message}");
            }

            // Walk children using the managed TreeWalker
            try
            {
                var walker = TreeWalker.ControlViewWalker;
                var child = walker.GetFirstChild(element);
                while (child != null)
                {
                    WalkUITree(child, result, depth + 1, maxDepth, currentZoomPath);
                    child = walker.GetNextSibling(child);
                }
            }
            catch (Exception ex)
            {
                result.AppendLine($"{indent}  • Error walking children: {ex.Message}");
            }
        }
        catch (Exception ex)
        {
            var indent = new string(' ', depth * 2);
            result.AppendLine($"{indent}• Error processing element: {ex.Message}");
        }
    }

    private T GetSafeProperty<T>(Func<T> getter, T defaultValue)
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
}
