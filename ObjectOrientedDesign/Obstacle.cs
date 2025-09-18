namespace ObjectOrientedDesign;

abstract class Obstacle
{
    /// <summary>
    /// Gets the X coordinate of obstacle's position
    /// </summary>
    protected abstract int X { get; set; }
    
    /// <summary>
    /// Gets the Y coordinate of obstacle's position
    /// </summary>
    protected abstract int Y { get; set; }

    /// <summary>
    /// Initialises a new instance of an obstacle
    /// </summary>
    /// <param name="x">The x coordinate of the obstacle</param>
    /// <param name="y">The y coordinate of the obstacle</param>
    protected Obstacle(int x, int y)
    {
        X = x;
        Y = y;
    }

    /// <summary>
    /// Checks if a square is blocked based on its coordinates
    /// </summary>
    /// <param name="x">The x coordinate of the square</param>
    /// <param name="y">The y coordinate of the square</param>
    /// <returns>True if the square is blocked, false otherwise</returns>
    public abstract bool Block(int x, int y);
}

