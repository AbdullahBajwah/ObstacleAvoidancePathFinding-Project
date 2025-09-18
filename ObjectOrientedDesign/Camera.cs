namespace ObjectOrientedDesign;

class Camera : Obstacle
{
    private int _x;
    private int _y;
    private string _direction;

    /// <summary>
    /// Gets the X coordinate of camera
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
    /// Gets the Y coordinate of the camera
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
    /// Gets the Direction of the camera
    /// </summary>
    public string Direction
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
    /// Initialises a new of instance of camera using the parameters provided
    /// </summary>
    /// <param name="x">The x coordinate of the location of camera</param>
    /// <param name="y">The y coordinate of the location of the camera</param>
    /// <param name="direction">The direction camera is facing</param>
    public Camera(int x, int y, string direction) : base(x, y)
    {
        Direction = direction;
    }

    //Checks the squares blocked if the direction is south
    private bool SouthBlock(int px, int py)
    {
        if (py > Y)
        {
            return false;
        }

        int distance = Y - py;
        return px >= X - distance && px <= X + distance;
    }

    //Checks the squares blocked if the direction is north
    private bool NorthBlock(int px, int py)
    {
        if (py < Y)
        {
            return false;
        }

        int distance = py - Y;
        return px >= X - distance && px <= X + distance;
    }

    //Checks the squares blocked if the direction is east
    private bool EastBlock(int px, int py)
    {
        if (px < X)
        {
            return false;
        }

        int distance = px - X;
        return py >= Y - distance && py <= Y + distance;
    }

    //Checks the squares blocked if the direction is west
    private bool WestBlock(int px, int py)
    {
        if (px > X)
        {
            return false;
        }

        int distance = X - px;
        return py >= Y - distance && py <= Y + distance;
    }

    /// <summary>
    /// Determines the squares blocked based on the direction of the camera
    /// given by the user
    /// </summary>
    /// <param name="x">The x coordinate of the blocked square</param>
    /// <param name="y">The y coordinate of the blocked square</param>
    /// <returns>True if a square is blocked by camera, false otherwise</returns>
    public override bool Block(int x, int y)
    {
        if (x == X && y == Y)
        {
            return true;
        }
        else if (x != X || y != Y)
        {
            switch (Direction)
            {
                case "south":
                    return SouthBlock(x, y);
                case "north":
                    return NorthBlock(x, y);
                case "east":
                    return EastBlock(x, y);
                case "west":
                    return WestBlock(x, y);
            }
        }
        return false;
    }

    /// <summary>
    /// Checks the direction of the camera
    /// </summary>
    private static bool ValidDirection(string direction)
    {
        return direction == "north" || direction == "south" || direction == "east" || direction == "west";
    }

    /// <summary>
    /// Checks if the number of arguments are correct
    /// </summary>
    private static bool ValidInput(string[] input)
    {
        return input.Length == 5;
    }

    /// <summary>
    /// Checks validity of the coordinates of camera's location
    /// </summary>
    private static bool ValidCoords(string[] input, out int x, out int y)
    {
        bool xParse = int.TryParse(input[2], out x);
        bool yParse = int.TryParse(input[3], out y);

        return xParse && yParse;
    }

    /// <summary>
    /// Creates a new instance of camera if the input is valid
    /// </summary>
    /// <param name="input">The input array</param>
    /// <returns>A new instance of camera</returns>
    public static Camera Create(string[] input)
    {
        if (!ValidInput(input))
        {
            throw new ArgumentException("Incorrect number of arguments.");
        }

        if (!ValidCoords(input, out int x, out int y))
        {
            throw new ArgumentException("Coordinates are not valid integers.");
        }

        string direction = input[4];

        if (!ValidDirection(direction))
        {
            throw new ArgumentException("Direction must be 'north', 'south', 'east' or 'west'.");
        }

        Camera camera = new Camera(x, y, direction);
        return camera;
    }
}

