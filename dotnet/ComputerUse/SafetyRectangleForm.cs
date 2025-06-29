using System;
using System.Drawing;
using System.Windows.Forms;

namespace ComputerUse;

public partial class SafetyRectangleForm : Form
{
    private readonly Rectangle _targetRectangle;
    private readonly bool _showCrosshair;
    private readonly int _crosshairLength;
    private readonly int _crosshairThickness;

    public SafetyRectangleForm(Rectangle rectangle, bool crosshair = false)
    {
        _targetRectangle = rectangle;
        _showCrosshair = crosshair;

        // Calculate DPI scaling factor for crosshair dimensions
        using (var g = CreateGraphics())
        {
            float dpiScaling = g.DpiX / 96f;
            _crosshairLength = (int)(64 * dpiScaling);
            _crosshairThickness = (int)(3 * dpiScaling);
        }

        SuspendLayout();

        // Form properties for transparent overlay
        FormBorderStyle = FormBorderStyle.None;
        WindowState = FormWindowState.Normal;
        StartPosition = FormStartPosition.Manual;
        TopMost = true;
        ShowInTaskbar = false;
        BackColor = _showCrosshair ? Color.White : Color.Magenta;
        Opacity = 0.5; // 50% opacity
        TransparencyKey = Color.Lime;

        // Ensure no control box or minimize/maximize buttons
        ControlBox = false;
        MaximizeBox = false;
        MinimizeBox = false;

        // Set form size and position to match target rectangle
        Load += delegate
        {
            Bounds = Screen.PrimaryScreen!.Bounds;
        };

        // Enable double buffering to reduce flicker
        SetStyle(
            ControlStyles.AllPaintingInWmPaint
                | ControlStyles.UserPaint
                | ControlStyles.DoubleBuffer
                | ControlStyles.ResizeRedraw,
            true
        );

        ResumeLayout(false);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        var graphics = e.Graphics;
        graphics.Clear(Color.Lime);

        // Draw target rectangle
        using var rectangleBrush = new SolidBrush(_showCrosshair ? Color.White : Color.Magenta);
        graphics.FillRectangle(
            rectangleBrush,
            _targetRectangle.X,
            _targetRectangle.Y,
            _targetRectangle.Width,
            _targetRectangle.Height
        );

        // Draw crosshair if enabled
        if (_showCrosshair)
        {
            using var crosshairBrush = new SolidBrush(Color.Magenta);
            // Calculate crosshair position at center of rectangle
            int centerX = _targetRectangle.X + _targetRectangle.Width / 2;
            int centerY = _targetRectangle.Y + _targetRectangle.Height / 2;
            int halfLength = _crosshairLength / 2;
            int halfThickness = _crosshairThickness / 2;

            // Draw horizontal line
            graphics.FillRectangle(
                crosshairBrush,
                centerX - halfLength,
                centerY - halfThickness,
                _crosshairLength,
                _crosshairThickness
            );

            // Draw vertical line
            graphics.FillRectangle(
                crosshairBrush,
                centerX - halfThickness,
                centerY - halfLength,
                _crosshairThickness,
                _crosshairLength
            );
        }
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
    }
}
