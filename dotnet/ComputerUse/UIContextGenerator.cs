using System.Drawing;
using System.Text;

namespace ComputerUse;

public static class UIContextGenerator
{
    public static string GenerateContextText(
        string promptText,
        FileInfo screenshot,
        WindowInfo? focusedWindow,
        List<WindowInfo> unfocusedWindows,
        List<Coord> currentZoomPath,
        AccessibilityTreeWalker accessibilityTreeWalker,
        FileInfo? overviewScreenshot = null
    )
    {
        var contextBuilder = new StringBuilder();
        contextBuilder.AppendLine($"Goal: {promptText}");
        contextBuilder.AppendLine($"Current Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");

        // Format focused window information
        if (focusedWindow != null)
        {
            contextBuilder.AppendLine(
                $"Focused Window: {focusedWindow.Title} (Class: {focusedWindow.ClassName}, Process: {focusedWindow.ProcessImageName})"
            );
        }
        else
        {
            contextBuilder.AppendLine("Focused Window: None");
        }

        // Format unfocused windows as bullet points
        contextBuilder.AppendLine("Other Windows:");
        if (unfocusedWindows.Count > 0)
        {
            foreach (var window in unfocusedWindows)
            {
                contextBuilder.AppendLine(
                    $"  • {window.Title} (Class: {window.ClassName}, Process: {window.ProcessImageName}, HWND: {window.Handle})"
                );
            }
        }
        else
        {
            contextBuilder.AppendLine("  None");
        }
        contextBuilder.AppendLine();

        // Add accessibility tree information for the focused window
        if (focusedWindow != null)
        {
            var accessibilityTree = accessibilityTreeWalker.GetAccessibilityTree(focusedWindow.Handle, currentZoomPath);
            contextBuilder.AppendLine(accessibilityTree);
            contextBuilder.AppendLine();
        }

        // Add current zoom state information
        if (currentZoomPath.Count == 0)
        {
            contextBuilder.AppendLine("Current Zoom: Fullscreen view");
        }
        else
        {
            var zoomPathString = string.Join(",", currentZoomPath.Select(c => c.ToString()));
            contextBuilder.AppendLine($"Current Zoom: {zoomPathString}");
        }

        // Add click eligibility information
        if (currentZoomPath.Count < 2)
        {
            var moreZoomsNeeded = 2 - currentZoomPath.Count;
            contextBuilder.AppendLine(
                $"Click Status: You need to zoom in {moreZoomsNeeded} more time(s) before you can click for accuracy."
            );
        }
        else
        {
            contextBuilder.AppendLine(
                "Click Status: You are zoomed in enough to click accurately at the center of the current view."
            );
        }
        contextBuilder.AppendLine();

        // Calculate grid ranges for the primary screenshot
        using (var img = Image.FromFile(screenshot.FullName))
        {
            var aspectRatio = (double)img.Width / img.Height;
            var numColumns = Coord.CalculateColumns(aspectRatio);
            var numRows = Coord.NUM_ROWS;

            var maxColumn = (char)('A' + numColumns - 1);
            var maxRow = numRows - 1;

            if (overviewScreenshot != null)
            {
                // Dual screenshot mode - explain both images
                contextBuilder.AppendLine("Two screenshots provided:");
                contextBuilder.AppendLine(
                    $"1. Zoomed-in screenshot: Grid ranges A-{maxColumn}, 0-{maxRow} - Use these coordinates for precise targeting"
                );
                contextBuilder.AppendLine(
                    "2. Overview screenshot: Shows the zoomed area (highlighted in magenta) within the full desktop context"
                );

                // Calculate overview grid ranges
                using (var overviewImg = Image.FromFile(overviewScreenshot.FullName))
                {
                    var overviewAspectRatio = (double)overviewImg.Width / overviewImg.Height;
                    var overviewNumColumns = Coord.CalculateColumns(overviewAspectRatio);
                    var overviewMaxColumn = (char)('A' + overviewNumColumns - 1);
                    var overviewMaxRow = Coord.NUM_ROWS - 1;

                    contextBuilder.AppendLine($"   Overview grid ranges: A-{overviewMaxColumn}, 0-{overviewMaxRow}");
                }
            }
            else
            {
                // Single screenshot mode
                contextBuilder.AppendLine($"Screenshot grid ranges: A-{maxColumn}, 0-{maxRow}");
            }
        }

        contextBuilder.AppendLine();
        contextBuilder.AppendLine("Please analyze the screenshot and decide what action to take next.");
        contextBuilder.AppendLine("You can use the following tools:");
        contextBuilder.AppendLine("- zoom_in: Zoom into a specific grid coordinate");
        contextBuilder.AppendLine("- zoom_out: Zoom out one level");
        contextBuilder.AppendLine("- zoom_fullscreen: Return to fullscreen view");
        contextBuilder.AppendLine("- pan: Move the current zoom view by grid offsets");
        contextBuilder.AppendLine(
            "- mouse_click: Click at the center of the current zoom view (requires sufficient zoom level)"
        );
        contextBuilder.AppendLine("- key_press: Press a key combination");
        contextBuilder.AppendLine("- type: Type text");
        contextBuilder.AppendLine("- focus_window: Bring a specific window to the foreground using its HWND number");
        contextBuilder.AppendLine();
        contextBuilder.AppendLine("Screenshots are automatically provided after each action.");
        contextBuilder.AppendLine("If you believe the task is complete, respond without calling any tools.");

        return contextBuilder.ToString();
    }
}
