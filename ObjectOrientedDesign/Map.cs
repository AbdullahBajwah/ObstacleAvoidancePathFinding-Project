namespace ObjectOrientedDesign;

class Map
{
    /// <summary>
    /// Checks the number of arguments
    /// </summary>
    private static bool ValidInput(string[] input)
    {
        return input.Length == 5;
    }

    /// <summary>
    /// Checks the validity of coordinates
    /// </summary>
    private static bool ValidCoords(string[] input, out int x, out int y)
    {
        bool xParse = int.TryParse(input[1], out x);
        bool yParse = int.TryParse(input[2], out y);

        return xParse && yParse;
    }

    /// <summary>
    /// Checks validity of width and height
    /// </summary>
    private static bool ValidDimension(string[] input, out int width, out int height)
    {
        bool Width = int.TryParse(input[3], out width) && width > 0;
        bool Height = int.TryParse(input[4], out height) && height > 0;

        return Width && Height;
    }

    /// <summary>
    /// Draws the map using the x and y coordinate of south western cell and the width and height of map
    /// </summary>
    /// <param name="input">The input array</param>
    /// <exception cref="ArgumentException">throws an exception for an invalid input</exception>
    public static void ValidMap(string[] input)
    {
        if (!ValidInput(input))
        {
            throw new ArgumentException("Incorrect number of arguments.");
        }

        if (!ValidCoords(input, out int x, out int y))
        {
            throw new ArgumentException("Coordinates are not valid integers.");
        }

        if (!ValidDimension(input, out int width, out int height))
        {
            throw new ArgumentException("Width and height must be valid positive integers.");
        }
    }

    public static void DrawMap(int x, int y, int width, int height)
    {
        Console.WriteLine("Here is a map of obstacles in the selected region:");
        for (int i = y + height - 1; i >= y; i--)
        {
            for (int j = x; j < x + width; j++)
            {
                char symbol = '.';
                foreach (var guard in Program.guards)
                {
                    if (guard.Block(j, i))
                    {
                        symbol = 'G';
                        break;
                    } 
                }
                if (symbol == '.')
                {
                    foreach (var fence in Program.fences)
                    {
                        if (fence.Block(j, i))
                        {
                            symbol = 'F';
                            break;
                        }
                    }
                }
                if (symbol == '.')
                {
                    foreach (var camera in Program.cameras)
                    {
                        if (camera.Block(j, i))
                        {
                            symbol = 'C';
                            break;
                        }
                    }
                }
                if (symbol == '.')
                {
                    foreach (var sensor in Program.sensors)
                    {
                        if (sensor.Block(j, i))
                        {
                            symbol = 'S';
                            break;
                        }
                    }
                }
                Console.Write(symbol); 
            }
            Console.WriteLine();
        }
    }
}
