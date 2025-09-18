using System.Security.Cryptography.X509Certificates;
namespace ObjectOrientedDesign;

class Program
{
    /// <summary>
    /// List for storing guard
    /// </summary>
    public static List<Guard> guards = new List<Guard>();
    
    /// <summary>
    /// List for storing fences
    /// </summary>
    public static List<Fence> fences = new List<Fence>();
    
    /// <summary>
    /// List for storing cameras
    /// </summary>
    public static List<Camera> cameras = new List<Camera>();
    
    /// <summary>
    /// List for storing sensors
    /// </summary>
    public static List<Sensor> sensors = new List<Sensor>();

    static void Main(string[] args)
    { 
        Console.WriteLine("Welcome to Threat Counter System 101.");
        Console.WriteLine();
        Console.WriteLine("Valid commands are:");
        Console.WriteLine("add guard <x> <y>: registers a guard obstacle");
        Console.WriteLine("add fence <x> <y> <orientation> <length>: registers a fence obstacle. Orientation must be 'east' or 'north'.");
        Console.WriteLine("add sensor <x> <y> <radius>: registers a sensor obstacle");
        Console.WriteLine("add camera <x> <y> <direction>: registers a camera obstacle. Direction must be 'north', 'south', 'east' or 'west'.");
        Console.WriteLine("check <x> <y>: checks whether a location and its surroundings are safe");
        Console.WriteLine("map <x> <y> <width> <height>: draws a text-based map of registered obstacle");
        Console.WriteLine("path <agent x> <agent y> <objective x> <objective y>: finds a path free of obstacles");
        Console.WriteLine("help: displays this help message");
        Console.WriteLine("exit: closes this program");
        Console.WriteLine();


        string input;


        do
        {
            Console.WriteLine("Enter command:");
            input = Console.ReadLine();
            input.ToLower();
            string[] tempInput = input.Split(' ');
            if (tempInput[0] != "add" && tempInput[0] != "check" && tempInput[0] != "map" && tempInput[0] != "path" &&
                tempInput[0] != "help" && tempInput[0] != "exit")
            {
                Console.WriteLine($"Invalid option: {tempInput[0]}\nType 'help' to see a list of commands.");
            }
            else
            {
                if (tempInput[0] == "add")
                {
                    if (tempInput.Length < 2)
                    {
                        Console.WriteLine("You need to specify an obstacle type.");
                    }
                    else
                    {
                        string obstacle = tempInput[1];
                        if (tempInput.Length == 2 && obstacle != "guard" && obstacle != "fence" &&
                            obstacle != "camera" && obstacle != "sensor")
                        {
                            Console.WriteLine("Invalid obstacle type.");
                        }
                        else if (obstacle == "guard")
                        {
                            try
                            {
                                Guard guard = Guard.Create(tempInput);
                                if (guard != null)
                                {
                                    guards.Add(guard);
                                    Console.WriteLine("Successfully added guard obstacle.");
                                }
                            }
                            catch (ArgumentException e)
                            {
                                Console.WriteLine(e.Message);
                            }

                        }
                        else if (obstacle == "fence")
                        {
                            try
                            {
                                Fence fence = Fence.Create(tempInput);
                                if (fence != null)
                                {
                                    fences.Add(fence);
                                    Console.WriteLine("Successfully added fence obstacle.");
                                }
                            }
                            catch (ArgumentException e)
                            {
                                Console.WriteLine(e.Message);
                            }

                        }
                        else if (obstacle == "camera")
                        {
                            try
                            {
                                Camera camera = Camera.Create(tempInput);
                                if (camera != null)
                                {
                                    cameras.Add(camera);
                                    Console.WriteLine("Successfully added camera obstacle.");
                                }
                            }
                            catch (ArgumentException e)
                            {
                                Console.WriteLine(e.Message);
                            }
                        }
                        else if (obstacle == "sensor")
                        {
                            try
                            {
                                Sensor sensor = Sensor.Create(tempInput);
                                if (sensor != null)
                                {
                                    sensors.Add(sensor);
                                    Console.WriteLine("Successfully added sensor obstacle.");
                                }
                            }
                            catch (ArgumentException e)
                            {
                                Console.WriteLine(e.Message);
                            }

                        }
                    }
                }
                else if (tempInput[0] == "check")
                {
                    try
                    {
                        Check.Validity(tempInput);
                        int x = int.Parse(tempInput[1]);
                        int y = int.Parse(tempInput[2]);

                        if (Check.IsBlocked(x, y))
                        {
                            Console.WriteLine("Agent, your location is compromised. Abort mission.");
                        }
                        else
                        {
                            bool northBlocked = Check.IsBlocked(x, y + 1);
                            bool southBlocked = Check.IsBlocked(x, y - 1);
                            bool eastBlocked = Check.IsBlocked(x + 1, y);
                            bool westBlocked = Check.IsBlocked(x - 1, y);

                            if (northBlocked && southBlocked && eastBlocked && westBlocked)
                            {
                                Console.WriteLine("You cannot safely move in any direction. Abort mission.");
                            }
                            else
                            {
                                Console.WriteLine("You can safely take any of the following directions:");
                                if (!northBlocked)
                                {
                                    Console.WriteLine("North");
                                }

                                if (!southBlocked)
                                {
                                    Console.WriteLine("South");
                                }

                                if (!eastBlocked)
                                {
                                    Console.WriteLine("East");
                                }

                                if (!westBlocked)
                                {
                                    Console.WriteLine("West");
                                }
                            }
                        }
                    }
                    catch (ArgumentException e)
                    {
                        Console.WriteLine(e.Message);
                    }
                }
                else if (tempInput[0] == "map")
                {
                    try
                    {
                        Map.ValidMap(tempInput);
                        int x = int.Parse(tempInput[1]);
                        int y = int.Parse(tempInput[2]);
                        int width = int.Parse(tempInput[3]);
                        int height = int.Parse(tempInput[4]);
                        
                        Map.DrawMap(x, y, width, height);
                    }
                    catch (ArgumentException e)
                    {
                        Console.WriteLine(e.Message);
                    }
                }
                else if (tempInput[0] == "help")
                {
                    if (tempInput.Length != 1)
                    {
                        Console.WriteLine("Incorrect number of arguments.");
                    }
                    else
                    {
                        Console.WriteLine("Valid commands are:");
                        Console.WriteLine("add guard <x> <y>: registers a guard obstacle");
                        Console.WriteLine("add fence <x> <y> <orientation> <length>: registers a fence obstacle. Orientation must be 'east' or 'north'.");
                        Console.WriteLine("add sensor <x> <y> <radius>: registers a sensor obstacle");
                        Console.WriteLine("add camera <x> <y> <direction>: registers a camera obstacle. Direction must be 'north', 'south', 'east' or 'west'.");
                        Console.WriteLine("check <x> <y>: checks whether a location and its surroundings are safe");
                        Console.WriteLine("map <x> <y> <width> <height>: draws a text-based map of registered obstacle");
                        Console.WriteLine("path <agent x> <agent y> <objective x> <objective y>: finds a path free of obstacles");
                        Console.WriteLine("help: displays this help message");
                        Console.WriteLine("exit: closes this program");
                        Console.WriteLine();
                    }
                }
                else if (tempInput[0] == "path")
                {
                    if (tempInput.Length != 5)
                    {
                        Console.WriteLine("Incorrect number of arguments.");
                    }
                    else if (!int.TryParse(tempInput[1], out int startX) || !int.TryParse(tempInput[2], out int startY))
                    {
                        Console.WriteLine("Agent coordinates are not valid integers.");
                    }
                    else if (!int.TryParse(tempInput[3], out int goalX) || !int.TryParse(tempInput[4], out int goalY))
                    {
                        Console.WriteLine("Objective coordinates are not valid integers.");
                    }
                    else if (startX == goalX && startY == goalY)
                    {
                        Console.WriteLine("Agent, you are already at the objective.");
                    }
                    else if (Node.IsObstructed(goalX, goalY))
                    {
                        Console.WriteLine("The objective is blocked by an obstacle and cannot be reached.");
                    }
                    else
                    {
                        List<Node> path = Node.FindPath(startX, startY, goalX, goalY);
                        if (path != null)
                        {
                            Console.WriteLine("The following path will take you to the objective:");

                            int totalDistance = 0;
                            string currentDirection = "";

                            for (int i = 0; i < path.Count - 1; i++)
                            {
                                Node from = path[i];
                                Node to = path[i + 1];
                                string direction = Node.GetDirection(from, to);
                                int distance = Node.GetDistance(from, to);

                                if (direction == currentDirection)
                                {
                                    totalDistance += distance;

                                }
                                else
                                {
                                    if (!string.IsNullOrEmpty(currentDirection))
                                    {
                                        string distanceStr = totalDistance == 1 ? "klick" : "klicks";
                                        Console.WriteLine(
                                            $"Head {currentDirection} for {totalDistance} {distanceStr}.");
                                    }

                                    currentDirection = direction;
                                    totalDistance = distance;
                                }
                            }

                            if (!string.IsNullOrEmpty(currentDirection))
                            {
                                string distanceStr = totalDistance == 1 ? "klick" : "klicks";
                                Console.WriteLine($"Head {currentDirection} for {totalDistance} {distanceStr}.");
                            }

                        }
                        else
                        {
                            Console.WriteLine("There is no safe path to the objective.");
                        }
                    }
                }
            }
        } while (input != "exit");

        Console.WriteLine("Your safety is our priority, Stay safe.");
    }
}   