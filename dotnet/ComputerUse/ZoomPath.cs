using System.Drawing;

namespace ComputerUse;

public readonly record struct ZoomPath(List<Coord> Coords)
{
    public Rectangle GetRectangle(Size screenSize)
    {
        var rectangle = new Rectangle(0, 0, screenSize.Width, screenSize.Height);

        // Iteratively zoom in.
        foreach (var coord in Coords)
        {
            // Calculate grid dimensions based on current rectangle's aspect ratio
            var aspectRatio = (double)rectangle.Width / rectangle.Height;
            var numColumns = Coord.CalculateColumns(aspectRatio);
            var numRows = Coord.NUM_ROWS;

            var x = rectangle.X + coord.ColumnIndex * rectangle.Width / numColumns;
            var y = rectangle.Y + coord.RowIndex * rectangle.Height / numRows;
            var width = rectangle.Width / numColumns;
            var height = rectangle.Height / numRows;
            rectangle = new Rectangle(x, y, width, height);
        }

        return rectangle;
    }

    /// <summary>
    /// Generate the necessary zoom path such that the center of the zoomed-in grid cell
    /// is inside the provided rectangle. Provides the shortest zoom path that makes it
    /// anywhere inside the provided rectangle.
    /// </summary>
    /// <param name="targetRectangle">Rectangle in screen coordinates</param>
    /// <param name="screenSize">Size of the screen</param>
    /// <returns>ZoomPath that will place the grid cell center inside the target rectangle</returns>
    public static ZoomPath ForTarget(Rectangle targetRectangle, Size screenSize)
    {
        var coords = new List<Coord>();
        var currentRectangle = new Rectangle(0, 0, screenSize.Width, screenSize.Height);

        // Calculate the center point of the target rectangle
        var targetCenter = new Point(
            targetRectangle.X + targetRectangle.Width / 2,
            targetRectangle.Y + targetRectangle.Height / 2
        );

        // Keep zooming in until we find a grid cell that contains the target rectangle
        while (true)
        {
            // Calculate grid dimensions based on current rectangle's aspect ratio
            var aspectRatio = (double)currentRectangle.Width / currentRectangle.Height;
            var numColumns = Coord.CalculateColumns(aspectRatio);
            var numRows = Coord.NUM_ROWS;

            // Calculate grid cell dimensions
            var cellWidth = currentRectangle.Width / numColumns;
            var cellHeight = currentRectangle.Height / numRows;

            // Find which grid cell contains the target center
            var columnIndex = Math.Min((targetCenter.X - currentRectangle.X) / cellWidth, numColumns - 1);
            var rowIndex = Math.Min((targetCenter.Y - currentRectangle.Y) / cellHeight, numRows - 1);

            // Calculate the rectangle of this grid cell
            var cellX = currentRectangle.X + columnIndex * cellWidth;
            var cellY = currentRectangle.Y + rowIndex * cellHeight;
            var cellRectangle = new Rectangle(cellX, cellY, cellWidth, cellHeight);

            // Calculate the center point of this grid cell (where we would click)
            var cellCenter = new Point(
                cellRectangle.X + cellRectangle.Width / 2,
                cellRectangle.Y + cellRectangle.Height / 2
            );

            // Check if the target rectangle contains the center of this grid cell
            if (targetRectangle.Contains(cellCenter))
            {
                // The click point (cell center) is inside the target, we're done
                coords.Add(new Coord(rowIndex, columnIndex));
                break;
            }

            // Target doesn't contain the cell center, add this coordinate and zoom deeper
            coords.Add(new Coord(rowIndex, columnIndex));
            currentRectangle = cellRectangle;

            // Safety check to prevent infinite recursion
            if (coords.Count > 10) // Arbitrary reasonable limit
            {
                break;
            }
        }

        return new ZoomPath(coords);
    }

    /// <summary>
    /// Checks if this zoom path is a prefix of another zoom path.
    /// </summary>
    /// <param name="other">The other zoom path to compare against</param>
    /// <returns>True if this zoom path is a prefix of the other</returns>
    public bool IsPrefixOf(ZoomPath other)
    {
        if (Coords.Count > other.Coords.Count)
            return false;

        for (int i = 0; i < Coords.Count; i++)
        {
            if (!Coords[i].Equals(other.Coords[i]))
                return false;
        }

        return true;
    }

    /// <summary>
    /// Gets the zoom path steps needed to navigate from the current zoom state to reach a target zoom path.
    /// If the current path is a prefix of the target, returns the suffix (remaining steps).
    /// If not a prefix, returns "zoom_fullscreen" followed by the full target path.
    /// </summary>
    /// <param name="currentZoomPath">The current zoom state</param>
    /// <param name="targetZoomPath">The target zoom path (absolute from fullscreen)</param>
    /// <returns>String describing the steps needed to reach the target</returns>
    public static string GetRelativeZoomSteps(List<Coord> currentZoomPath, ZoomPath targetZoomPath)
    {
        var currentPath = new ZoomPath(currentZoomPath);

        if (currentPath.IsPrefixOf(targetZoomPath))
        {
            // Current is a prefix, return the suffix (remaining steps)
            var remainingSteps = targetZoomPath.Coords.Skip(currentZoomPath.Count).ToList();
            if (remainingSteps.Count == 0)
                return "already at target location";

            return string.Join(",", remainingSteps.Select(c => c.ToString()));
        }
        else
        {
            // Not a prefix, need to go fullscreen first
            if (targetZoomPath.Coords.Count == 0)
                return "zoom_fullscreen";

            return $"zoom_fullscreen then {string.Join(",", targetZoomPath.Coords.Select(c => c.ToString()))}";
        }
    }
}
