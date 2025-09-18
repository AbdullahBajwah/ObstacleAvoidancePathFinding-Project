namespace ObjectOrientedDesign;

class Check
{
    /// <summary>
    /// Gets the X coordinate
    /// </summary>
    public int X { get; set; }
    
    /// <summary>
    /// Gets the Y coordinate
    /// </summary>
    public int Y { get; set; }

    /// <summary>
    /// Checks the number of arguments
    /// </summary>
    private static bool ValidInput(string[] input)
    {
        return input.Length == 3;
    }

    /// <summary>
    /// Determines the validity of coordinates
    /// </summary>
    private static bool ValidCoords(string[] input, out int x, out int y)
    {
        bool xParse = int.TryParse(input[1], out x);
        bool yParse = int.TryParse(input[2], out y);

        return xParse && yParse;
    }

    /// <summary>
    /// Determines if the input or the coordinates are invalid
    /// </summary>
    /// <param name="input">The input array</param>
    /// <exception cref="ArgumentException">Exception to handle invalid input</exception>
    public static void Validity(string[] input)
    {
        if (!ValidInput(input))
        {
            throw new ArgumentException("Incorrect number of arguments.");
        }

        if (!ValidCoords(input, out int x, out int y))
        {
            throw new ArgumentException("Coordinates are not valid integers.");
        }
    }
    
    /// <summary>
    /// Method to check if a square is blocked by any obstacle by iterating in the list
    /// </summary>
    /// <param name="x">x coordinate of blocked square</param>
    /// <param name="y">y coordinate of blocked square</param>
    /// <returns>True is square is blocked by any obstacle, false otherwise</returns>
    public static bool IsBlocked(int x, int y)
    {
        foreach (var guard in Program.guards)
        {
            if (guard.Block(x, y))
            {
                return true;
            }
        }

        foreach (var fence in Program.fences)
        {
            if (fence.Block(x, y))
            {
                return true;
            }
        }

        foreach (var camera in Program.cameras)
        {
            if (camera.Block(x, y))
            {
                return true;
            }
        }

        foreach (var sensor in Program.sensors)
        {
            if (sensor.Block(x, y))
            {
                return true;
            }
        }

        return false;
    }
}

