using Xunit;

namespace adventOfCode._2025.Day4;

public class Day4
{
    private const string ExampleInput = """
                                        ..@@.@@@@.
                                        @@@.@.@.@@
                                        @@@@@.@.@@
                                        @.@@@@..@.
                                        @@.@@@@.@@
                                        .@@@@@@@.@
                                        .@.@.@.@@@
                                        @.@@@.@@@@
                                        .@@@@@@@@.
                                        @.@.@@@.@.
                                        """;
    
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
    private readonly record struct Position(Coordinate Coordinate, char Char);

    private readonly record struct Map(char[][] Matrix)
    {
        public bool Move(Position position, Direction[] directions, out Position moved)
        {
            var movedCoordinate = position.Coordinate.Move(directions);

            if (!Matrix.IsInBounds(movedCoordinate))
            {
                moved = default;
                return false;
            }

            moved = new Position(movedCoordinate, Matrix.At(movedCoordinate));
            return true;
        }
    }

    [Fact]
    public void First()
    {
        var input = InputHelper.GetInputLines();

        var map = GetMap(input);

        var sum = 0;
        foreach (var coordinate in map.Matrix.FindAll('@'))
        {
            var neightboars = 0;
            foreach (var direction in AllDirections)
            {
                var moved = map.Move(new Position(coordinate, '@'), direction, out var neightboar);
                neightboars += moved && neightboar.Char is '@' ? 1 : 0;
            }

            sum += neightboars < 4 ?  1 : 0;
        }

        Assert.Equal(1384, sum);
    }

    [Fact]
    public void Second()
    {
        // var input = ExampleInput.GetExampleInputLines();
        var input = InputHelper.GetInputLines();

        var map = GetMap(input);

        var sum = 0;

        while (true)
        {
            var toBeRemoved = new List<Coordinate>();
            foreach (var coordinate in map.Matrix.FindAll('@'))
            {
                var neightboars = 0;
                foreach (var direction in AllDirections)
                {
                    var moved = map.Move(new Position(coordinate, '@'), direction, out var neightboar);
                    neightboars += moved && neightboar.Char is '@' ? 1 : 0;
                }

                if (neightboars < 4)
                {
                    toBeRemoved.Add(coordinate);
                }
            }

            if(toBeRemoved.Count is 0) break;

            sum += toBeRemoved.Count;

            foreach (var coordinate in toBeRemoved)
            {
                map.Matrix.At(coordinate) = '.';
            }
        }

        Assert.Equal(8013, sum);
    }

    private static Map GetMap(string[] input) => new(input.ToGrid());
}