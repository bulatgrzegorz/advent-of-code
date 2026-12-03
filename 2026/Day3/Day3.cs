using Xunit;

namespace adventOfCode._2026.Day3;

public class Day3
{
    private const string ExampleInput = """
                                        #####
                                        #####
                                        #####
                                        #####
                                        #####
                                        """;

    private readonly record struct Position(Coordinate Coordinate, char Char);

    private readonly record struct Map(char[][] Matrix)
    {
        public bool GetPosition(Coordinate coordinate, out Position position)
        {
            position = default;
            if (!Matrix.IsInBounds(coordinate)) return false;
            
            position = new Position(coordinate, Matrix.At(coordinate));
            
            return true;
        }

        public IEnumerable<Position> GetPositions(char lookingFor) => GetPositions(0, 0, lookingFor);
        
        public IEnumerable<Position> GetPositions(int minRow, int minCol, char lookingFor)
        {
            for (var row = minRow; row < Matrix.Length; row++)
            {
                for (var col = minCol; col < Matrix[0].Length; col++)
                {
                    if(Matrix[row][col] != lookingFor) continue;
                    yield return new Position(new Coordinate(row, col), Matrix[row][col]);
                }
            }
        }

        public bool Move(Position position, ReadOnlySpan<Direction> directions, int times, out Position moved) =>
            GetPosition(position.Coordinate.Move(directions, times), out moved);
    }
    
    [Fact]
    public void Example()
    {
        var map = GetMap(ExampleInput.GetExampleInputLines());

        var rows = map.Matrix.Length;
        var cols = map.Matrix[0].Length;

        var squares = 0;
        foreach (var position in map.GetPositions('#'))
        {
            var (row, col) = position.Coordinate;
            var maxSquareSize = Math.Min(rows - row, cols - col);
            var currentPosition = new Position(new Coordinate(row, col), map.Matrix[row][col]);

            for (int i = 1; i < maxSquareSize; i++)
            {
                if (!map.Move(currentPosition, [Direction.Right], i, out var moved) || moved.Char != '#') continue;
                if (!map.Move(currentPosition, [Direction.Down], i, out moved) || moved.Char != '#') continue;
                if (!map.Move(currentPosition, [Direction.Right, Direction.Down], i, out moved) || moved.Char != '#') continue;

                squares++;
            }
        }

        Assert.Equal(30, squares);
    }
    
    [Fact]
    public void First()
    {
        var map = GetMap(InputHelper.GetInputLines());

        var rows = map.Matrix.Length;
        var cols = map.Matrix[0].Length;
        
        var squares = 0;

        foreach (var position in map.GetPositions('#'))
        {
            for (var i = 1; i < Math.Min(rows - position.Coordinate.Row, cols - position.Coordinate.Col); i++)
            {
                if(!map.Move(position, [Direction.Right], i, out var moved) || moved.Char is not '#') continue;
                if(!map.Move(position, [Direction.Down], i, out moved) || moved.Char is not '#') continue;
                if(!map.Move(position, [Direction.Right, Direction.Down], i, out moved) || moved.Char is not '#') continue;
                    
                squares++;
            }
        }
        
        Assert.Equal(368, squares);
    }
    
    [Fact]
    public void Second()
    {
        var map = GetMap(InputHelper.GetInputLines());
        
        HashSet<(Coordinate, Coordinate)> visited = [];
        
        var squares = 0;
        foreach (var startingPosition in map.GetPositions('#'))
        {
            pairLooking: foreach (var position in map.GetPositions(startingPosition.Coordinate.Row, startingPosition.Coordinate.Col, '#'))
            {
                if (position.Coordinate == startingPosition.Coordinate) continue;

                var vector = position.Coordinate - startingPosition.Coordinate;
                var current = position.Coordinate;
                
                for (var i = 0; i < 3; i++)
                {
                    vector = vector.Rotate90Cw();
                    current += vector;
                    
                    if (!map.GetPosition(current, out var pos) || pos.Char is not '#') continue pairLooking;
                    if (visited.Contains((current, vector))) continue pairLooking;
                }

                squares++;

                visited.Add((startingPosition.Coordinate, vector));
            }
        }
        
        Assert.Equal(2072, squares);
    }
    
    private static Map GetMap(string[] input)
    {
        return new Map([
            .. input
                .Select(x => x.ToCharArray())
        ]);
    }
}