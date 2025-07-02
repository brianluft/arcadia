using System.Windows.Forms;

namespace ComputerUse;

public class GetUIContextCommand : ICommand
{
    private readonly ScreenUse _screenUse;
    private readonly WindowWalker _windowWalker;
    private readonly AccessibilityTreeWalker _accessibilityTreeWalker;
    private readonly StatusReporter _statusReporter;

    public string OutputFile { get; set; } = string.Empty;

    public GetUIContextCommand(
        ScreenUse screenUse,
        WindowWalker windowWalker,
        AccessibilityTreeWalker accessibilityTreeWalker,
        StatusReporter statusReporter
    )
    {
        _screenUse = screenUse;
        _windowWalker = windowWalker;
        _accessibilityTreeWalker = accessibilityTreeWalker;
        _statusReporter = statusReporter;
    }

    public async Task ExecuteAsync()
    {
        try
        {
            _statusReporter.Report("Generating UI context...");

            // Create storage folder for screenshot
            var tempDir = Path.GetTempPath();
            var storageFolder = new StorageFolder(tempDir);

            // Take a fullscreen screenshot
            var screenshotFile = storageFolder.GenerateFilename("png");
            var screenshots = _screenUse.TakeScreenshots(null); // null = fullscreen

            try
            {
                screenshots.Primary.Save(screenshotFile.FullName, System.Drawing.Imaging.ImageFormat.Png);

                // Get window information
                var focusedWindow = _windowWalker.GetFocusedWindow();
                var unfocusedWindows = _windowWalker.GetUnfocusedWindows();

                // Generate context text using the shared function
                var contextText = UIContextGenerator.GenerateContextText(
                    promptText: "Test UI context generation",
                    screenshot: screenshotFile,
                    focusedWindow: focusedWindow,
                    unfocusedWindows: unfocusedWindows,
                    currentZoomPath: new List<Coord>(), // Empty for fullscreen
                    accessibilityTreeWalker: _accessibilityTreeWalker,
                    overviewScreenshot: null
                );

                // Ensure output directory exists
                var outputFileInfo = new FileInfo(OutputFile);
                outputFileInfo.Directory?.Create();

                // Write context to output file
                await File.WriteAllTextAsync(OutputFile, contextText);

                _statusReporter.Report($"UI context written to: {OutputFile}");
            }
            finally
            {
                screenshots.Primary.Dispose();
                screenshots.Overview?.Dispose();

                // Clean up temporary screenshot
                try
                {
                    if (File.Exists(screenshotFile.FullName))
                        File.Delete(screenshotFile.FullName);
                }
                catch
                {
                    // Ignore cleanup errors
                }
            }
        }
        catch (Exception ex)
        {
            var errorMessage = $"Error generating UI context: {ex.Message}\n\nStack trace:\n{ex.StackTrace}";
            MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _statusReporter.Report(errorMessage);
            throw;
        }
    }
}
