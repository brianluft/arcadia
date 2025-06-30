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

            // Check if the target rectangle fits within this grid cell
            if (cellRectangle.Contains(targetRectangle))
            {
                // Target fits within this cell, we're done
                coords.Add(new Coord(rowIndex, columnIndex));
                break;
            }

            // Target doesn't fit, add this coordinate and zoom deeper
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
}
