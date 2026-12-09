using System.Diagnostics.CodeAnalysis;
using Xunit;

namespace adventOfCode._2026.Day9;

public class Day9
{
    private static readonly char[] Pipes = ['|', '-', 'F', '7', 'L', 'J'];

    private const string ExampleInput = """
                                        ...#..
                                        ......
                                        F...F.
                                        L..7..
                                        ......
                                        ...#..
                                        """;

    [Fact]
    public void Example()
    {
        var map = ExampleInput.GetExampleInputLines().ToGrid();

        FillKnown(map);

        Assert.Equal(290521, Score(map));
    }

    [Fact]
    public void First()
    {
        var map = InputHelper.GetInputLines().ToGrid();

        FillKnown(map);

        Assert.Equal(7958330233, Score(map));
    }

    [Fact]
    public void Second()
    {
        var map = InputHelper.GetInputLines().ToGrid();

        FillKnown(map);

        Assert.True(FillWhole(map, out var solution));
        Assert.Equal(8738057346, Score(solution));
    }

    private static long Score(char[][] map) => map.EnumerateAll().Sum(x => CharToCost(map.At(x)) * GetFactor(x));

    // copies each row too, so later writes to the source don't leak into the snapshot
    private static char[][] Snapshot(char[][] map) => [.. map.Select(row => (char[])row.Clone())];

    private static Direction CharToDirection(char value, Direction previous) => (value, previous) switch
    {
        ('|', Direction.Up or Direction.Down) => previous,
        ('-', Direction.Left or Direction.Right) => previous,
        ('F', Direction.Up) => Direction.Right,
        ('F', Direction.Left) => Direction.Down,
        ('7', Direction.Up) => Direction.Left,
        ('7', Direction.Right) => Direction.Down,
        ('L', Direction.Down) => Direction.Right,
        ('L', Direction.Left) => Direction.Up,
        ('J', Direction.Down) => Direction.Left,
        ('J', Direction.Right) => Direction.Up,
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, null)
    };

    private static bool FillWhole(char[][] map, [NotNullWhen(true)] out char[][]? solution)
    {
        solution = null;

        map.TryFind('.', out var coordinate);
        foreach (var c in Pipes.Where(x => IsValid(map, coordinate, x)))
        {
            var snapshot = Snapshot(map);
            snapshot.At(coordinate) = c;

            if (!FillKnown(snapshot)) continue;
            if (ClosesSmallLoop(snapshot, coordinate)) continue;
            if (!snapshot.TryFind('.', out _))
            {
                if (!IsContinuous(snapshot)) continue;

                solution = snapshot;
                return true;
            }

            if (!FillWhole(snapshot, out var nestedSolution)) continue;

            solution = nestedSolution;
            return true;
        }

        return false;
    }

    private static bool IsContinuous(char[][] map)
    {
        var all = map.FindAllExcept('#').ToArray();
        var someCoordinate = map.Find('-');
        var alreadyVisited = new HashSet<Coordinate> { someCoordinate };
        var previousDirection = Direction.Right;

        while (true)
        {
            var direction = CharToDirection(map.At(someCoordinate), previousDirection);
            if (!map.Move(someCoordinate, direction, out var moved)) return false;

            if (!alreadyVisited.Add(moved))
            {
                return !all.Except(alreadyVisited).Any();
            }

            someCoordinate = moved;
            previousDirection = direction;
        }
    }

    // follows the pipe from start; true if it comes back to start without covering every non-'#' cell
    private static bool ClosesSmallLoop(char[][] map, Coordinate start)
    {
        var direction = map.At(start) switch
        {
            '|' or 'L' or 'J' => Direction.Up,
            '-' or '7' => Direction.Left,
            _ => Direction.Down // F
        };
        var current = start;
        var length = 0;
        do
        {
            if (!map.Move(current, direction, out current)) return false;
            length++;
            var value = map.At(current);
            if (value == '.') return false; // open end, loop not closed yet
            direction = CharToDirection(value, direction);
        } while (current != start);

        return length < map.Sum(row => row.Count(c => c != '#'));
    }

    private static bool IsValid(char[][] map, Coordinate coordinate, char value)
    {
        if (value is '#' or '.') return true;

        foreach (var direction in Direction.All)
        {
            var opposite = (Direction)(((int)direction + 2) % 4); // enum order: Up, Left, Down, Right
            var connects = PointingDirectlyTo(opposite, value);
            if (!map.Move(coordinate, direction, out var moved))
            {
                if (connects) return false; // pipe leads off the map
                continue;
            }

            var neighbour = map.At(moved);
            if (neighbour == '.') continue;
            // both sides must agree; '#' never points back, so a pipe into a wall fails too
            if (connects != PointingDirectlyTo(direction, neighbour)) return false;
        }

        return true;
    }

    private static bool FillKnown(char[][] map)
    {
        // a fill only changes GetTrace of its 4 neighbours, so only those get re-checked
        var queue = new Queue<Coordinate>(map.FindAll('.'));
        while (queue.TryDequeue(out var unknown))
        {
            if (map.At(unknown) != '.' || GetTrace(map, unknown) is not {} x) continue;

            if (!IsValid(map, unknown, x)) return false;

            map.At(unknown) = x;
            if (ClosesSmallLoop(map, unknown)) return false;
            
            foreach (var (_, neighbour, value) in map.GetNeighbours(unknown))
            {
                if (value == '.') queue.Enqueue(neighbour);
            }
        }

        return true;
    }

    private static long GetFactor(Coordinate coordinate) => 1 + coordinate.Row + coordinate.Col * 1000;

    private static long CharToCost(char value) =>
        value switch
        {
            '|' => 2,
            '-' => 3,
            'F' => 5,
            '7' => 7,
            'L' => 11,
            'J' => 13,
            _ => 0
        };

    private static char? GetTrace(char[][] map, Coordinate coordinate)
    {
        var neighbours = map
            .GetNeighbours(coordinate, IsNotObstruction)
            .OrderBy(x => x.direction).ToList();

        var directlyPointing = neighbours.Where(x => PointingDirectlyTo(x.direction, x.value)).ToArray();
        if (directlyPointing.Length == 2) return Trace([.. directlyPointing.Select(x => x.direction)]);

        var indirectlyPointing = neighbours.Where(x => PointingIndirectlyTo(x.direction, x.value)).ToArray();
        return indirectlyPointing.Length == 2 ?
            Trace([.. indirectlyPointing.Select(x => x.direction)]) :
            null;

        char? Trace(Direction[] directions)
        {
            return directions switch
            {
                [Direction.Up, Direction.Left] => 'J',
                [Direction.Up, Direction.Down] => '|',
                [Direction.Up, Direction.Right] => 'L',

                [Direction.Left, Direction.Down] => '7',
                [Direction.Left, Direction.Right] => '-',

                [Direction.Down, Direction.Right] => 'F',

                _ => null
            };
        }
    }

    private static bool IsNotObstruction(Direction direction, char value) =>
        (value, direction) switch
        {
            ('#', _) => false,
            ('|', Direction.Left or Direction.Right) => false,
            ('-', Direction.Up or Direction.Down) => false,
            ('F', Direction.Right or Direction.Down) => false,
            ('L', Direction.Right or Direction.Up) => false,
            ('7', Direction.Left or Direction.Down) => false,
            ('J', Direction.Left or Direction.Up) => false,
            _ => true
        };

    private static bool PointingDirectlyTo(Direction direction, char value) =>
        (direction, value) switch
        {
            (Direction.Left, '-' or 'F' or 'L') => true,
            (Direction.Up, '|' or 'F' or '7') => true,
            (Direction.Right, '-' or '7' or 'J') => true,
            (Direction.Down, '|' or 'L' or 'J') => true,
            _ => false
        };

    private static bool PointingIndirectlyTo(Direction direction, char value) =>
        (direction, value) switch
        {
            (Direction.Left, '.' or '-' or 'F' or 'L') => true,
            (Direction.Up, '.' or '|' or 'F' or '7') => true,
            (Direction.Right, '.' or '-' or '7' or 'J') => true,
            (Direction.Down, '.' or '|' or 'L' or 'J') => true,
            _ => false
        };
}
