using Xunit;
using Xunit.Abstractions;

namespace adventOfCode._2026.Day3;

public class Day3
{
    private readonly ITestOutputHelper _testOutputHelper;

    public Day3(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
    }

    private const string ExampleInput = """
                                        #####
                                        #####
                                        #####
                                        #####
                                        #####
                                        """;

    
    public enum Direction { Up, Left, Down, Right }
    private static readonly Direction[][] AllDirections = [
        [Direction.Up], 
        [Direction.Down], 
        [Direction.Left],
        [Direction.Right],
        [Direction.Up, Direction.Left],
        [Direction.Up, Direction.Right],
        [Direction.Down, Direction.Left],
        [Direction.Down, Direction.Right],
    ];
    
    public readonly record struct Coordinate(int Row, int Col)
    {
        public Coordinate Move(Direction direction) => Move(direction, 1);
        
        public Coordinate Move(Direction direction, int times) => direction switch
        {
            Direction.Up => this with { Row = Row - times },
            Direction.Down => this with { Row = Row + times },
            Direction.Left => this with { Col = Col - times },
            Direction.Right => this with { Col = Col + times },
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
        };
        
        public static Vector2 operator- (Coordinate obj1, Coordinate obj2)
        {
            return new Vector2(obj1.Row - obj2.Row, obj1.Col - obj2.Col);
        }

        public (Coordinate newPoint, Vector2 vector) Rotate90Cw(Vector2 vector)
        {
            var rotated = vector.Rotate90Cw();
            return (new Coordinate(Row: Row + rotated.X, Col: Col + rotated.Y), rotated);
        }
    }
    
    private readonly record struct Position(Coordinate Coordinate, char Char);

    private readonly record struct Map(char[][] Matrix)
    {
        private readonly int _rows = Matrix.Length;
        private readonly int _cols = Matrix[0].Length;

        public bool GetPosition(int row, int col, out Position position)
        {
            position = default;
            if (row < 0 || row >= _rows || col < 0 || col >= _cols) return false;
            
            position = new Position(new Coordinate(row, col), Matrix[row][col]);
            
            return true;
        }

        public IEnumerable<Position> GetPositions(char lookingFor) => GetPositions(0, 0, lookingFor);
        
        public IEnumerable<Position> GetPositions(int minRow, int minCol, char lookingFor)
        {
            for (var row = minRow; row < Matrix.Length - 1; row++)
            {
                for (var col = minCol; col < Matrix[0].Length - 1; col++)
                {
                    if(Matrix[row][col] != lookingFor) continue;
                    yield return new Position(new Coordinate(row, col), Matrix[row][col]);
                }
            }
        }

        public bool Move(Position position, Direction[] directions, int times, out Position moved)
        {
            var movedCoordinate = directions.Aggregate(position.Coordinate, (current, direction) => current.Move(direction, times));

            if (movedCoordinate.Row < 0 || movedCoordinate.Row > _rows - 1 || movedCoordinate.Col < 0 || movedCoordinate.Col > _cols - 1)
            {
                moved = default;
                return false;
            }
            
            moved = new Position(movedCoordinate, Matrix[movedCoordinate.Row][movedCoordinate.Col]);
            return true;
        }
        
        public bool Move(Position position, Direction[] directions, out Position moved) => Move(position, directions, 1, out moved);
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
            var (row, col) = position.Coordinate;
            var maxSquareSize = Math.Min(rows - row, cols - col);
            var currentPosition = new Position(new Coordinate(row, col), map.Matrix[row][col]);

            for (int i = 1; i < maxSquareSize; i++)
            {
                if(!map.Move(currentPosition, [Direction.Right], i, out var moved) || moved.Char != '#') continue;
                if(!map.Move(currentPosition, [Direction.Down], i, out moved) || moved.Char != '#') continue;
                if(!map.Move(currentPosition, [Direction.Right, Direction.Down], i, out moved) || moved.Char != '#') continue;
                    
                squares++;
            }
        }
        
        Assert.Equal(368, squares);
    }
    
    [Fact]
    public void Second()
    {
        var map = GetMap(InputHelper.GetInputLines());
        
        var rows = map.Matrix.Length;
        var cols = map.Matrix[0].Length;
        
        var maxRow = rows - 1;
        var maxCol = cols - 1;
        
        HashSet<(Coordinate, Vector2)> visitedSquares = [];
        var squares = 0;

        foreach (var startingPosition in map.GetPositions('#'))
        {
            var (row, col) = startingPosition.Coordinate;
            
            
            for (var rowL = row; rowL < maxRow + 1; rowL++)
            {
                pairLooking: for (var colL = col; colL < maxCol + 1; colL++)
                {
                    if(rowL == row && colL == col) continue;
                    if(map.Matrix[rowL][colL] != '#') continue;
                        
                    var pairCoordinate  = new Coordinate(rowL, colL);
                    var vector = pairCoordinate - startingPosition.Coordinate;
                        
                    // if(visitedSquares.Contains((startingCoordinate, vector))) break pairLooking;

                    var current = pairCoordinate;
                    for (var i = 0; i < 3; i++)
                    {
                        var (next, nextVector) = current.Rotate90Cw(vector);
                            
                        vector = nextVector;
                        current = next;
                            
                        if(!map.GetPosition(next.Row, next.Col, out var pos) || pos.Char != '#') continue pairLooking;
                            
                        if(visitedSquares.Contains((current, nextVector))) continue pairLooking;
                    }
                        
                    squares++;

                    visitedSquares.Add((startingPosition.Coordinate, vector));
                }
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