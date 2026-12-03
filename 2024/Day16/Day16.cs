using Xunit;
using Distance = int;
using Node = (adventOfCode.Coordinate Coordinate, adventOfCode.Direction Orientation);

namespace adventOfCode._2024.Day16;

public class Day16
{
    [Fact]
    public void Test()
    {
        var grid = InputHelper.GetInputLines().ToGrid();
        // var grid = ExampleInput.GetExampleInputLines().ToGrid();

        var start = grid.Find('S');
        var end = grid.Find('E');

        var result = Dijkstra(grid, (start, Direction.Right), end);

        Assert.Equal(105508, result);
    }

    [Fact]
    public void Second()
    {
        var grid = InputHelper.GetInputLines().ToGrid();
        // var grid = ExampleInput.GetExampleInputLines().ToGrid();

        var start = grid.Find('S');
        var end = grid.Find('E');

        var shortestPath = Dijkstra(grid, (start, Direction.Right), end);

        var results = new List<HashSet<Coordinate>>();
        Traverse(grid, start, Direction.Right, end, shortestPath, 0, [], results);

        Assert.Equal(548, results.SelectMany(x => x).Distinct().Count());
    }

    private static void Traverse(char[][] grid, Coordinate pos, Direction or, Coordinate end,
        Distance pathDistance, Distance totalDistance, HashSet<Coordinate> path, List<HashSet<Coordinate>> results)
    {
        if (!path.Add(pos)) return;
        if (totalDistance > pathDistance) return;

        if(pos == end && totalDistance == pathDistance)
        {
            results.Add(path);
            return;
        }

        if(Dijkstra(grid, (pos, or), end) + totalDistance != pathDistance) return;

        foreach (var ((moved, orientation), distance) in GetNeighbours(grid, (pos, or)))
        {
            Traverse(grid, moved, orientation, end, pathDistance, totalDistance + distance, [..path], results);
        }
    }

    private static Distance Dijkstra(char[][] grid, Node start, Coordinate end) =>
        Graph.Dijkstra(start, node => node.Coordinate == end, node => GetNeighbours(grid, node));

    private static IEnumerable<(Node Node, Distance Distance)> GetNeighbours(char[][] grid, Node node)
    {
        foreach (var direction in Direction.All)
        {
            var movedCoordinate = node.Coordinate.Move(direction);
            if(grid.At(movedCoordinate) is '#') continue;

            var rotation = Math.Abs(direction - node.Orientation) % 2;
            yield return ((movedCoordinate, direction), rotation * 1000 + 1);
        }
    }
}
