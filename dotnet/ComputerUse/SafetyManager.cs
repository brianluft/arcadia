namespace ComputerUse;

public class SafetyManager
{
    public void ConfirmScreenshot(Rectangle rectangle)
    {
        using SafetyRectangleForm rectangleForm = new(rectangle);

        using System.Windows.Forms.Timer timer = new() { Interval = 1000, Enabled = true };
        timer.Tick += delegate
        {
            rectangleForm.Close();
            timer.Enabled = false;
        };

        rectangleForm.ShowDialog();
    }

    public void ConfirmClick(Point point)
    {
        // Calculate DPI scaling factor for crosshair dimensions (same as in SafetyRectangleForm)
        float dpiScaling;
        using (var g = Graphics.FromHwnd(IntPtr.Zero))
        {
            dpiScaling = g.DpiX / 96f;
        }

        int crosshairLength = (int)(64 * dpiScaling);
        int crosshairThickness = (int)(3 * dpiScaling);
        int formSize = crosshairLength + crosshairThickness;

        // Create rectangle centered on target point
        Rectangle crosshairRect = new(point.X - formSize / 2, point.Y - formSize / 2, formSize, formSize);

        // Show crosshair form at target point
        using SafetyRectangleForm rectangleForm = new(crosshairRect, crosshair: true);

        using System.Windows.Forms.Timer timer = new() { Interval = 2000, Enabled = true };
        timer.Tick += delegate
        {
            rectangleForm.Close();
            timer.Enabled = false;
        };

        rectangleForm.ShowDialog();
    }

    public void ConfirmType(string text)
    {
        // Create prompt message
        string message = $"AI is about to type the following text:\n\"{text}\"";

        // Show prompt form with 5 second countdown, centered on screen
        using var promptForm = new SafetyPromptForm(message, 3);
        var result = promptForm.ShowDialog();
        if (result != DialogResult.OK)
        {
            throw new OperationCanceledException("Type operation was canceled by user.");
        }
    }

    public void ConfirmKeyPress(string keyDescription)
    {
        // Create prompt message for key press
        string message = $"AI is about to press the following key combination:\n{keyDescription}";

        // Show prompt form with 5 second countdown, centered on screen
        using var promptForm = new SafetyPromptForm(message, 3);
        var result = promptForm.ShowDialog();
        if (result != DialogResult.OK)
        {
            throw new OperationCanceledException("Key press operation was canceled by user.");
        }
    }
}
