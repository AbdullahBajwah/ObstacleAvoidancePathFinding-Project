namespace ObjectOrientedDesign;

class Sensor : Obstacle
{
    private int _x;
    private int _y;
    private float _range;
    
    /// <summary>
    /// Gets the X coordinate of the Sensor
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
    /// Gets the Y coordinate of the Sensor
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
    /// Gets the Range of the Sensor
    /// </summary>
    public float Range
    {
        get
        {
            return _range;
        }
        set
        {
            _range = value;
        }
    }

    /// <summary>
    /// Initialises a new instance of the Sensor class
    /// </summary>
    /// <param name="x">The x coordinate of the sensor's location</param>
    /// <param name="y">The y coordinate of the sensor's location</param>
    /// <param name="range">The range of the sensor</param>
    public Sensor(int x, int y, float range) : base(x, y)
    {
        Range = range;
    }

    
    /// <summary>
    /// Calculates the Euclidean distance between the location of a square and the sensor's location
    /// </summary>
    /// <param name="x">The x coordinate of the square to be checked</param>
    /// <param name="y">The y coordinate of the square to be checked</param>
    /// <returns>The distance between two squares</returns>
    public float Distance(int x, int y)
    {
        float xdistance = x - X;
        float xsquared = xdistance * xdistance;
        float ydistance = y - Y;
        float ysquared = ydistance * ydistance;

        double result = Math.Sqrt(xsquared + ysquared);

        string distance = result.ToString();
        float finalDistance = float.Parse(distance);

        return finalDistance;

    }

    /// <summary>
    /// Uses the distance method to determine if a square is blocked by the sensor
    /// </summary>
    /// <param name="x">The x coordinate of a square</param>
    /// <param name="y">The y coordinate of a square</param>
    /// <returns>True if distance is less than or equal to range of sensor, false otherwise</returns>
    public override bool Block(int x, int y)
    {
        if (x == X && y == Y)
        {
            return true;
        }
        else if (Distance(x, y) <= Range)
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// Checks the number of arguments provided
    /// </summary>
    private static bool ValidInput(string[] input)
    {
        return input.Length == 5;
    }

    /// <summary>
    /// Checks the validity of the coordinates provided
    /// </summary>
    private static bool ValidCoords(string[] input, out int x, out int y)
    {
        bool xParse = int.TryParse(input[2], out x);
        bool yParse = int.TryParse(input[3], out y);

        return xParse & yParse;
    }

    /// <summary>
    /// Checks validity of range of sensor
    /// </summary>
    private static bool ValidRange(string[] input, out float range)
    {
        bool rangeParse = float.TryParse(input[4], out range) && range > 0;
        return rangeParse;
    }

    /// <summary>
    /// Checks if the input is invalid, if not creates a new instance of sensor
    /// </summary>
    /// <param name="input">The input array</param>
    /// <returns>A new instance of sensor</returns>
    public static Sensor Create(string[] input)
    {
        if (!ValidInput(input))
        {
            throw new ArgumentException("Incorrect number of arguments.");
        }

        if (!ValidCoords(input, out int x, out int y))
        {
            throw new ArgumentException("Coordinates are not valid integers.");
        }

        if (!ValidRange(input, out float range))
        {
            throw new ArgumentException("Range must be a valid positive number.");
        }

        Sensor sensor = new Sensor(x, y, range);
        return sensor;
    }
}

