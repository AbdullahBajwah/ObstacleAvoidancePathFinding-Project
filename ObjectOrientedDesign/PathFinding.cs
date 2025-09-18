using System.Runtime.CompilerServices;
using System.Xml;

namespace ObjectOrientedDesign;

public class Node : IComparable<Node>
{
    /// <summary>
    /// Gets X coordinate
    /// </summary>
    public int X { get; set; }

    /// <summary>
    /// Gets Y coordinate
    /// </summary>
    public int Y { get; set; }

    public int G { get; set; }

    public int H { get; set; }

    public int F { get; set; }

    public Node Parent { get; set; }

    public Node(int x, int y)
    {
        X = x;
        Y = y;
        G = int.MaxValue;
    }

    public int CompareTo(Node other)
    {
        return F.CompareTo(other.F);
    }

    public override bool Equals(object obj)
    {
        return obj is Node node && X == node.X && Y == node.Y;
    }

    public override int GetHashCode()
    {
        return (X, Y).GetHashCode();
    }

    /// <summary>
    /// Calculates the path needed to reach from start node to the goal node
    /// </summary>
    /// <param name="startX">X coordinate of the agent</param>
    /// <param name="startY">Y coordinate of the agent</param>
    /// <param name="goalX">X coordinate of the agent</param>
    /// <param name="goalY">Y coordinate of the agent</param>
    /// <returns>A path in the form of list which contains the nodes, if no path is found returns null</returns>
    public static List<Node> FindPath(int startX, int startY, int goalX, int goalY)
    {
        Node start = new Node(startX, startY);
        Node goal = new Node(goalX, goalY);
        List<Node> openList = new List<Node>();
        HashSet<Node> closedList = new HashSet<Node>();

        start.G = 0;
        start.H = Heuristic(start, goal);
        start.F = start.G + start.H;
        openList.Add(start);

        while (openList.Count > 0)
        {
            Node current = openList.OrderBy(node => node.F).First();
            if (current.Equals(goal))
            {
                return ReconstructPath(current);
            }

            openList.Remove(current);
            closedList.Add(current);

            List<Node> neighbours = GetNeighbours(current);
            foreach (Node neighbour in neighbours)
            {
                if (closedList.Contains(neighbour) || IsObstructed(neighbour.X, neighbour.Y))
                {
                    continue;
                }

                int tentativeG = current.G + 1;
                if (!openList.Contains(neighbour) || tentativeG < neighbour.G)
                {
                    neighbour.Parent = current;
                    neighbour.G = tentativeG;
                    neighbour.H = Heuristic(neighbour, goal);
                    neighbour.F = neighbour.G + neighbour.H;

                    if (!openList.Contains(neighbour))
                    {
                        openList.Add(neighbour);
                    }
                }
            }
        }

        return null;
    }

    /// <summary>
    /// Method to get the neighbours of each node
    /// </summary>
    private static List<Node> GetNeighbours(Node node)
    {
        List<Node> neighbours = new List<Node>();
        int[] dx = { -1, 1, 0, 0 };
        int[] dy = { 0, 0, -1, 1 };

        for (int i = 0; i < 4; i++)
        {
            int newX = node.X + dx[i];
            int newY = node.Y + dy[i];

            neighbours.Add(new Node(newX, newY));
        }

        return neighbours;
    }

    /// <summary>
    /// Calculates Manhattan distance between two nodes
    /// </summary>
    private static int Heuristic(Node a, Node b)
    {
        return Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
    }

    /// <summary>
    /// Reconstructs the path using the nodes list
    /// </summary>
    private static List<Node> ReconstructPath(Node node)
    {
        List<Node> path = new List<Node>();
        while (node != null)
        {
            path.Add(node);
            node = node.Parent;
        }

        path.Reverse();
        return path;
    }

    /// <summary>
    /// Checks if a node is obstructed by any obstacle
    /// </summary>
    /// <param name="x">x coordinate of the node</param>
    /// <param name="y">y coordinate of the node</param>
    /// <returns>True if a node is blocked by any obstacle, false otherwise</returns>
    public static bool IsObstructed(int x, int y)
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
    
    /// <summary>
    /// Gets the direction of the node where the agent needs to head to from the current node
    /// </summary>
    /// <param name="from">The current node</param>
    /// <param name="to">The next node</param>
    /// <returns>The direction of the next node, otherwise returns an empty string</returns>
    public static string GetDirection(Node from, Node to)
    {
        if (to.X > from.X)
        {
            return "east";
        }

        if (to.X < from.X)
        {
            return "west";
        }

        if (to.Y > from.Y)
        {
            return "north";
        }

        if (to.Y < from.Y)
        {
            return "south";
        }

        return "";
    }

    /// <summary>
    /// Gets the Manhattan distance from the current node to the next node
    /// </summary>
    /// <param name="from">The current node</param>
    /// <param name="to">The next node</param>
    /// <returns>The distance between two nodes</returns>
    public static int GetDistance(Node from, Node to)
    {
        return Math.Abs(to.X - from.X) + Math.Abs(to.Y - from.Y);
    }
}

    
