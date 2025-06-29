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
        SafetyRectangleForm? crosshairForm = null;
        try
        {
            // Calculate DPI scaling factor for crosshair dimensions (same as in SafetyRectangleForm)
            float dpiScaling;
            using (var g = System.Drawing.Graphics.FromHwnd(IntPtr.Zero))
            {
                dpiScaling = g.DpiX / 96f;
            }

            int crosshairLength = (int)(64 * dpiScaling);
            int crosshairThickness = (int)(3 * dpiScaling);
            int formSize = crosshairLength + crosshairThickness;

            // Create rectangle centered on target point
            Rectangle crosshairRect = new Rectangle(point.X - formSize / 2, point.Y - formSize / 2, formSize, formSize);

            // Show crosshair form at target point
            crosshairForm = new SafetyRectangleForm(crosshairRect, crosshair: true);
            crosshairForm.Show();

            // Create prompt message
            string message = $"AI is about to click at position:\nX: {point.X}, Y: {point.Y}";

            // Show prompt form with 5 second countdown
            using var promptForm = new SafetyPromptForm(message, 3);
            // Position prompt near crosshair form bounds, not just the target point
            PositionFormNearRectangle(promptForm, crosshairForm.Bounds);

            var result = promptForm.ShowDialog();
            if (result != DialogResult.OK)
            {
                throw new OperationCanceledException("Click operation was canceled by user.");
            }
        }
        finally
        {
            crosshairForm?.Close();
            crosshairForm?.Dispose();
        }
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

    private void PositionFormNearRectangle(Form form, Rectangle targetRect)
    {
        var screen = Screen.FromRectangle(targetRect);
        var workingArea = screen.WorkingArea;

        // Try positioning to the right of the rectangle
        int preferredX = targetRect.Right + 10;
        int preferredY = targetRect.Top;

        // Ensure form stays within screen bounds
        if (preferredX + form.Width > workingArea.Right)
        {
            // Try left side
            preferredX = targetRect.Left - form.Width - 10;
            if (preferredX < workingArea.Left)
            {
                // Try below
                preferredX = targetRect.Left;
                preferredY = targetRect.Bottom + 10;

                if (preferredY + form.Height > workingArea.Bottom)
                {
                    // Try above
                    preferredY = targetRect.Top - form.Height - 10;
                    if (preferredY < workingArea.Top)
                    {
                        // Default to center of working area
                        preferredX = workingArea.Left + (workingArea.Width - form.Width) / 2;
                        preferredY = workingArea.Top + (workingArea.Height - form.Height) / 2;
                    }
                }
            }
        }

        // Clamp to working area bounds
        preferredX = Math.Max(workingArea.Left, Math.Min(preferredX, workingArea.Right - form.Width));
        preferredY = Math.Max(workingArea.Top, Math.Min(preferredY, workingArea.Bottom - form.Height));

        form.StartPosition = FormStartPosition.Manual;
        form.Location = new Point(preferredX, preferredY);
    }

    private void PositionFormNearPoint(Form form, Point targetPoint)
    {
        var screen = Screen.FromPoint(targetPoint);
        var workingArea = screen.WorkingArea;

        // Try positioning to the right of the point
        int preferredX = targetPoint.X + 20;
        int preferredY = targetPoint.Y - form.Height / 2;

        // Ensure form stays within screen bounds
        if (preferredX + form.Width > workingArea.Right)
        {
            // Try left side
            preferredX = targetPoint.X - form.Width - 20;
            if (preferredX < workingArea.Left)
            {
                // Try below
                preferredX = targetPoint.X - form.Width / 2;
                preferredY = targetPoint.Y + 20;

                if (preferredY + form.Height > workingArea.Bottom)
                {
                    // Try above
                    preferredY = targetPoint.Y - form.Height - 20;
                    if (preferredY < workingArea.Top)
                    {
                        // Default to center of working area
                        preferredX = workingArea.Left + (workingArea.Width - form.Width) / 2;
                        preferredY = workingArea.Top + (workingArea.Height - form.Height) / 2;
                    }
                }
            }
        }

        // Clamp to working area bounds
        preferredX = Math.Max(workingArea.Left, Math.Min(preferredX, workingArea.Right - form.Width));
        preferredY = Math.Max(workingArea.Top, Math.Min(preferredY, workingArea.Bottom - form.Height));

        form.StartPosition = FormStartPosition.Manual;
        form.Location = new Point(preferredX, preferredY);
    }
}
