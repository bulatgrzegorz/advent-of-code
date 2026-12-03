using Xunit;

namespace adventOfCode._2024.Day20;

public class Day20
{
    [Fact]
    public void First()
    { 
        var input = InputHelper.GetInputLines().ToGrid();
        
        var cheats = Calculate(input, 2);

        Assert.Equal(1321, cheats);
    }
    
    [Fact]
    public void Second()
    { 
        var input = InputHelper.GetInputLines().ToGrid();
        
        var cheats = Calculate(input, 20);

        Assert.Equal(971737, cheats);
    }

    private static int Calculate(char[][] input, int maxCheatDistance)
    {
        var start = input.Find('S');
        var end = input.Find('E');
        var path = GetPath(start, end, input);
        var pathIndexes = Enumerable.Range(0, path.Length).ToArray();
        
        int Cheats(int i)
        {
            var result = 0;
            foreach (var j in pathIndexes[..i])
            {
                var cheatDistance = path[i].ManhattanDistance(path[j]);
                // end---------i<---cheat--->j-------start
                //   ^----x----^             ^
                //   ^----------y------------|
                // saving is difference between normal distance from j to i and cheat distance
                // to get distance from j to i we have to:
                // calculate difference between x and y (which is (path.Length - j) - (path.Length - i) = i - j
                var saving = (i - j) - cheatDistance;
                if (cheatDistance <= maxCheatDistance && saving >= 100) result++;
            }
            
            return result;
        }

        var cheats = pathIndexes.AsParallel().Select(Cheats).Sum();
        return cheats;
    }

    private static Coordinate[] GetPath(Coordinate start, Coordinate end, char[][] grid)
    {
        List<Coordinate> path = [start];
        var (previous, current) = (default(Coordinate), start);
        while (current != end)
        {
            foreach (var direction in Direction.All)
            {
                var moved = current.Move(direction);
                if(grid.At(moved) is '#') continue;
                if(moved == previous) continue;
                
                (previous, current) = (current, moved);
                path.Add(current);
                break;
            }
        }

        return path.ToArray();
    }
}