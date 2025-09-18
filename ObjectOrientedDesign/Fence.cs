namespace ObjectOrientedDesign;

class Fence : Obstacle
{
    private int _x;
    private int _y;
    private int _length;
    private string _direction;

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
    /// Gets the Length of the fence
    /// </summary>
    public int Length
    {
        get
        {
            return _length;
        }
        set
        {
            _length = value;
        }
    }

    /// <summary>
    /// Gets the direction of the fence
    /// </summary>
    public string Orientation
    {
        get
        {
            return _direction;
        }
        set
        {
            _direction = value;
        }
    }

    /// <summary>
    /// Initialises a new instance of Fence using the parameters in the constructor
    /// </summary>
    /// <param name="x">The x coordinate of Fence's position</param>
    /// <param name="y">The y coordinate of Fence's position</param>
    /// <param name="length">The length of the fence</param>
    /// <param name="direction">The direction in which the fence is facing</param>
    public Fence(int x, int y, int length, string direction) : base(x, y)
    {
        Length = length;
        Orientation = direction;
    }

    /// <summary>
    /// Determines the squares blocked by the fence
    /// </summary>
    /// <param name="x">The x coordinate of the squares blocked by the fence</param>
    /// <param name="y">The y coordinate of the squares blocked by the fence</param>
    /// <returns>True if a square is blocked by the fence, false otherwise</returns>
    public override bool Block(int x, int y)
    {
        if (Orientation == "east")
        {
            return x >= X && x < X + Length && y == Y;
        }
        else if (Orientation == "north")
        {
            return x == X && y >= Y && y < Y + Length;
        }

        return false;
    }

    /// <summary>
    /// Determines if the orientation of fence is valid or not
    /// </summary>
    private static bool ValidOrientation(string orientation)
    {
        return orientation == "east" || orientation == "north";
    }

    /// <summary>
    /// Determines if the number of arguments are correct
    /// </summary>
    private static bool ValidInput(string[] input)
    {
        return input.Length == 6;
    }

    /// <summary>
    /// Determines the validity of coordinates of the fence
    /// </summary>
    private static bool ValidCoords(string[] input, out int x, out int y)
    {
        bool xParse = int.TryParse(input[2], out x);
        bool yParse = int.TryParse(input[3], out y);

        return xParse && yParse;
    }

    /// <summary>
    /// Validates the length of the fence
    /// </summary>
    private static bool ValidLength(string[] input, out int length)
    {
        bool lengthParse = int.TryParse(input[5], out length) && length > 0;
        return lengthParse;
    }
    
    /// <summary>
    /// Checks if all conditions are true and creates a new instance
    /// of fence class when the user gives input to create a fence
    /// </summary>
    /// <param name="input">The input array</param>
    /// <returns>A new instance of fence class if the input is valid</returns>
    public static Fence Create(string[] input)
    {
        if (!ValidInput(input))
        {
            throw new ArgumentException("Incorrect number of arguments.");
        }

        if (!ValidCoords(input, out int x, out int y))
        {
            throw new ArgumentException("Coordinates are not valid integers.");
        }

        string orientation = input[4];

        if (!ValidOrientation(orientation))
        {
            throw new ArgumentException("Orientation must be 'east' or 'north'.");
        }

        if (!ValidLength(input, out int length))
        {
            throw new ArgumentException("Length must be a valid integer greater than 0.");
        }

        Fence fence = new Fence(x, y, length, orientation);
        return fence;
    }
}

