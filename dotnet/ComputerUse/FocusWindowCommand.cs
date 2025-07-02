namespace ComputerUse;

public class FocusWindowCommand : ICommand
{
    private readonly WindowWalker _windowWalker;

    public string Hwnd { get; set; } = string.Empty;

    public FocusWindowCommand(WindowWalker windowWalker)
    {
        _windowWalker = windowWalker;
    }

    public async Task ExecuteAsync()
    {
        try
        {
            // Parse the HWND string to IntPtr
            if (!IntPtr.TryParse(Hwnd, out IntPtr windowHandle))
            {
                MessageBox.Show($"Invalid HWND format: {Hwnd}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Attempt to focus the window
            bool success = _windowWalker.FocusWindow(windowHandle);

            if (success)
            {
                MessageBox.Show(
                    $"Window with HWND {Hwnd} has been focused successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            else
            {
                MessageBox.Show(
                    $"Failed to focus window with HWND {Hwnd}. The window may not exist or be accessible.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Error focusing window: {ex.Message}",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }

        await Task.CompletedTask;
    }
}
