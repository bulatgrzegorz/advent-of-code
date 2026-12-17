using System.Collections.Immutable;

namespace adventOfCode;

// Order matters: neighbouring values are perpendicular, which 2024 Day16 uses to price turns.
public enum Direction { Up, Left, Down, Right }

public readonly record struct Coordinate(int Row, int Col)
{
    public Coordinate Move(Direction direction, int steps = 1) => direction switch
    {
        Direction.Up => this with { Row = Row - steps },
        Direction.Down => this with { Row = Row + steps },
        Direction.Left => this with { Col = Col - steps },
        Direction.Right => this with { Col = Col + steps },
        _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
    };

    public Coordinate Move(ReadOnlySpan<Direction> directions, int steps = 1)
    {
        var moved = this;
        foreach (var direction in directions)
        {
            moved = moved.Move(direction, steps);
        }

        return moved;
    }

    public bool IsInBounds(int rows, int cols) => Row >= 0 && Row < rows && Col >= 0 && Col < cols;

    public int ManhattanDistance(Coordinate other) => Math.Abs(Row - other.Row) + Math.Abs(Col - other.Col);

    // Coordinate used as a vector; rows grow downwards, so Right rotates into Down.
    public Coordinate Rotate90Cw() => new(Col, -Row);

    public static Coordinate operator +(Coordinate a, Coordinate b) => new(a.Row + b.Row, a.Col + b.Col);
    public static Coordinate operator -(Coordinate a, Coordinate b) => new(a.Row - b.Row, a.Col - b.Col);
    public static bool operator <(Coordinate a, Coordinate b) => a.Row < b.Row || a.Row == b.Row && a.Col < b.Col;
    public static bool operator >(Coordinate a, Coordinate b) => a.Row > b.Row || a.Row == b.Row && a.Col > b.Col;
    public static Coordinate operator *(int factor, Coordinate coordinate) => new(coordinate.Row * factor, coordinate.Col * factor);
}

public static class DirectionExtensions
{
    private static readonly ImmutableArray<Direction> Orthogonal = [Direction.Up, Direction.Down, Direction.Left, Direction.Right];

    extension(Direction)
    {
        public static ImmutableArray<Direction> All => Orthogonal;

        public static Direction FromArrow(char arrow) =>
            TryFromArrow(arrow, out var direction) ? direction : throw new ArgumentOutOfRangeException(nameof(arrow), arrow, null);

        public static bool TryFromArrow(char arrow, out Direction direction)
        {
            (var isArrow, direction) = arrow switch
            {
                '^' => (true, Direction.Up),
                'v' => (true, Direction.Down),
                '<' => (true, Direction.Left),
                '>' => (true, Direction.Right),
                _ => (false, default(Direction))
            };

            return isArrow;
        }
    }
}

public static class GridExtensions
{
    extension(IEnumerable<string> lines)
    {
        public char[][] ToGrid() => lines.Select(line => line.ToCharArray()).ToArray();
    }

    extension<T>(T[][] grid)
    {
        public int Rows => grid.Length;
        public int Cols => grid[0].Length;
        public bool IsInBounds(Coordinate coordinate) => coordinate.IsInBounds(grid.Length, grid[0].Length);

        public ref T At(Coordinate coordinate) => ref grid[coordinate.Row][coordinate.Col];

        public Coordinate Find(T value)
        {
            foreach (var coordinate in grid.FindAll(value))
            {
                return coordinate;
            }

            throw new InvalidOperationException($"Could not find '{value}' in the grid");
        }

        public bool IsEdge(Coordinate c) => 
            c.Row is 0 || c.Row == grid.Rows - 1 || 
            c.Col is 0 || c.Col == grid.Cols - 1;

        
        public IEnumerable<(Coordinate coordinate, T val)> TopEdge() => 
            Enumerable
                .Range(0, grid.Cols)
                .Select(i => new Coordinate(0, i))
                .Select(coordinate => (coordinate, grid.At(coordinate)));
        
        public IEnumerable<(Coordinate coordinate, T val)> BottomEdge() => 
            Enumerable
                .Range(0, grid.Cols)
                .Select(i => new Coordinate(grid.Rows - 1, i))
                .Select(coordinate => (coordinate, grid.At(coordinate)));
        
        public IEnumerable<(Coordinate coordinate, T val)> LeftEdge() => 
            Enumerable
                .Range(0, grid.Rows)
                .Select(i => new Coordinate(i, 0))
                .Select(coordinate => (coordinate, grid.At(coordinate)));
            
        public IEnumerable<(Coordinate coordinate, T val)> RightEdge() => 
            Enumerable
                .Range(0, grid.Rows)
                .Select(i => new Coordinate(i, grid.Cols - 1))
                .Select(coordinate => (coordinate, grid.At(coordinate)));
        
        public bool TryFind(T value, out Coordinate result)
        {
            foreach (var coordinate in grid.FindAll(value))
            {
                result = coordinate;
                return true;
            }

            result = default;
            return false;
        }
        
        public IEnumerable<Coordinate> FindAllExcept(T value)
        {
            for (var row = 0; row < grid.Length; row++)
            {
                for (var col = 0; col < grid[row].Length; col++)
                {
                    if (!EqualityComparer<T>.Default.Equals(grid[row][col], value)) yield return new Coordinate(row, col);
                }
            }
        }
        
        public IEnumerable<Coordinate> FindAll(T value)
        {
            for (var row = 0; row < grid.Length; row++)
            {
                for (var col = 0; col < grid[row].Length; col++)
                {
                    if (EqualityComparer<T>.Default.Equals(grid[row][col], value)) yield return new Coordinate(row, col);
                }
            }
        }
        
        public IEnumerable<Coordinate> FindAll(Func<T, bool> predicate)
        {
            for (var row = 0; row < grid.Length; row++)
            {
                for (var col = 0; col < grid[row].Length; col++)
                {
                    if (predicate(grid[row][col])) yield return new Coordinate(row, col);
                }
            }
        }
        
        public IEnumerable<Coordinate> FindAll(Func<T, Coordinate, bool> predicate)
        {
            for (var row = 0; row < grid.Length; row++)
            {
                for (var col = 0; col < grid[row].Length; col++)
                {
                    var coordinate = new Coordinate(row, col);
                    if (predicate(grid[row][col], coordinate)) yield return coordinate;
                }
            }
        }
        
        public IEnumerable<Coordinate> EnumerateAll()
        {
            for (var row = 0; row < grid.Length; row++)
            {
                for (var col = 0; col < grid[row].Length; col++)
                {
                    yield return new Coordinate(row, col);
                }
            }
        }
        
        public IEnumerable<(Direction direction, Coordinate neighbor, T value)> GetNeighbours(Coordinate coordinate, Func<Direction, T, bool>? predicate = null)
        {
            if(!grid.IsInBounds(coordinate)) yield break;
            
            foreach (var direction in Direction.All)
            {
                var movedCoordinate = coordinate.Move(direction);
                if(!grid.IsInBounds(movedCoordinate)) continue;
                
                var neighbor = grid.At(movedCoordinate);
                if(!(predicate?.Invoke(direction, neighbor) ?? true)) continue;
                
                yield return (direction, movedCoordinate, grid.At(movedCoordinate));
            }
        }
        
        public bool Move(Coordinate coordinate, Direction direction, out Coordinate moved)
        {
            moved = coordinate.Move(direction);
            return grid.IsInBounds(moved);
        }
    }
}
