using System.Text.RegularExpressions;
using Xunit;
using Distance = int;

namespace adventOfCode._2024.Day18;

public class Day18
{
    [Fact]
    public void Test()
    {
        var rows = 71;
        var cols = 71;

        var input = InputHelper.GetInput();
        var walls = new HashSet<Coordinate>();
        foreach (var match in Regex.Matches(input, @"(\d+),(\d+)").Take(1024))
        {
            var row = int.Parse(match.Groups[1].Value);
            var col = int.Parse(match.Groups[2].Value);
            
            walls.Add(new(row, col));
        }


        var start = new Coordinate(0, 0);
        var end = new Coordinate(rows - 1, cols - 1);

        var result = Graph.Dijkstra(start, coordinate => coordinate == end, coordinate => GetNeighbours(walls, coordinate));

        Assert.Equal(382, result);
    }
    
    [Fact]
    public void Second()
    {
        var rows = 71;
        var cols = 71;

        var start = new Coordinate(0, 0);
        var end = new Coordinate(rows - 1, cols - 1);
        var input = InputHelper.GetInput();
        var walls = new List<Coordinate>();
        foreach (Match match in Regex.Matches(input, @"(\d+),(\d+)"))
        {
            var row = int.Parse(match.Groups[1].Value);
            var col = int.Parse(match.Groups[2].Value);
            
            walls.Add(new(row, col));
        }
        
        var (lo, hi) = (0, walls.Count);
        while (hi - lo > 1) {
            var m = (lo + hi) / 2;
            var fallen = walls.Take(m).ToHashSet();
            if (Graph.BreadthFirstSearch(start, x => x == end, coordinate => GetNeighbours(fallen, coordinate).Select(x => x.Coordinate)) < 0) {
                hi = m;
            } else {
                lo = m;
            }
        }
        
        Assert.Equal(new Coordinate(6, 36), walls[lo]);
    }

    private static IEnumerable<(Coordinate Coordinate, Distance distance)> GetNeighbours(HashSet<Coordinate> walls, Coordinate coordinate)
    {
        foreach (var direction in Direction.All)
        {
            var movedCoordinate = coordinate.Move(direction);
            if(movedCoordinate is {Col: < 0 or > 70} or {Row: < 0 or > 70}) continue;
            if(walls.Contains(movedCoordinate)) continue;
                
            yield return (movedCoordinate, 1);
        }
    }
}