namespace ObjectOrientedDesign;

class Guard : Obstacle
{
    private int _x;
    private int _y;
    
    /// <summary>
    /// Gets the X coordinate
    /// </summary>
    protected override int X
    {
        get
        {
            return _x;
        }
        set
        {
            _x = value;
        }
    }
    
    /// <summary>
    /// Gets the Y coordinate
    /// </summary>
    protected override int Y
    {
        get
        {
            return _y;
        }
        set
        {
            _y = value;
        }
    }

    /// <summary>
    /// Initialises a new instance of Guard class using the coordinates in the constructor
    /// </summary>
    /// <param name="x"> The x coordinate of guard's position</param>
    /// <param name="y">The y coordinate of guard's position</param>
    protected Guard(int x, int y) : base(x, y)
    {
        
    }

    /// <summary>
    /// Checks if the guard is blocking a specified square
    /// </summary>
    /// <param name="x">x coordinate of square</param>
    /// <param name="y">y coordinate of square</param>
    /// <returns>True if the square is blocked false otherwise</returns>
    public override bool Block(int x, int y)
    {
        return X == x && Y == y;
    }

    /// <summary>
    /// Determines if number of arguments is valid
    /// </summary>
    private static bool ValidInput(string[] input)
    {
        return input.Length == 4;
    }

    /// <summary>
    /// Determines whether the given coordinates for guard are valid signed 32-bit integers
    /// </summary>
    private static bool ValidCoords(string[] input, out int x, out int y)
    {
        bool xparsed = int.TryParse(input[2], out x);
        bool yparsed = int.TryParse(input[3], out y);
        return xparsed && yparsed;
    }



    /// <summary>Checks if the input is invalid, if not creates a new guard</summary>
    /// <param name="input">The input array</param>
    /// <returns>A new instance of the Guard</returns>
    public static Guard Create(string[] input)
    {
        if (!ValidInput(input))
        {
            throw new ArgumentException("Incorrect number of arguments.");
        }

        if (!ValidCoords(input, out int x, out int y))
        {
            throw new ArgumentException("Coordinates are not valid integers.");
        }

        Guard guard = new Guard(x, y);
        return guard;
    }
}

