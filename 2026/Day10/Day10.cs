using System.Collections.Frozen;
using Xunit;
using State = adventOfCode.Coordinate[];

namespace adventOfCode._2026.Day10;

public class Day10
{
    private static readonly string Separator = Environment.NewLine + Environment.NewLine;
    private const string ExampleInput = """
                                        ###################
                                        #@#...#@....#@....#
                                        #.#.#.#.###.#.#####
                                        #...#.#.#.#.#.#...#
                                        #.#####.#.#.#.#.#.#
                                        #....S#...#S#...#S#
                                        ###################

                                        #########################
                                        #@..#.#@....#@..#.#@....#
                                        #.###.#.#####.#.#.#####.#
                                        #.....#.#...#.#.#.#.#...#
                                        #####.#.#.###.###.#.#.###
                                        #....S#....S#....S#....S#
                                        #########################

                                        #########################
                                        #@..#...#@....#.#@......#
                                        #.#.#.#.#.#####.#.#.#####
                                        #.#...#.#.#.....#.#.....#
                                        #.#######.#.###.#.#####.#
                                        #...#...#.#...#.#.#...#.#
                                        #.#.#.###.###.#.#.###.#.#
                                        #.#....S#.....#S#...#..S#
                                        #########################
                                        """;

    [Fact]
    public void Example()
    {
        var input = ExampleInput;

        var result = Calculate(input);

        Assert.Equal(48384, result);
    }

    [Fact]
    public void First()
    {
        var input = InputHelper.GetInput();

        var result = Calculate(input);

        Assert.Equal(45237104640, result);
    }

    [Fact]
    public void Second()
    {
        var input = InputHelper.GetInput();

        var result = Calculate2(input);

        Assert.Equal(949939200, result);
    }

    private static long Calculate(string input)
    {
        long result = 1;
        foreach (var group in input.Split(Separator, StringSplitOptions.RemoveEmptyEntries))
        {
            var map = group.GetExampleInputLines().ToGrid();

            long groupSum = 0;
            foreach (var robot in map.FindAll('@'))
            {
                groupSum += Graph.BreadthFirstSearch(robot,
                    x => map.At(x) is 'S',
                    x => map
                        .GetNeighbours(x, (_, c) => c is '.' or 'S')
                        .Select(n => n.neighbor));
            }

            result *= groupSum;
        }

        return result;
    }

    private static long Calculate2(string input)
    {
        long result = 1;
        foreach (var group in input.Split(Separator, StringSplitOptions.RemoveEmptyEntries))
        {
            var map = group.GetExampleInputLines().ToGrid();

            var distances = 
                Graph.BreadthFirstDistances([..map.FindAll('S')], x => map
                        .GetNeighbours(x, (_, c) => c is not '#')
                        .Select(n => n.neighbor))
                    .ToFrozenDictionary();

            result *= FewestMoves([.. map.FindAll('@')], distances, map);
        }

        return result;
    }

    private static int FewestMoves(State start, FrozenDictionary<Coordinate, int> distances, char[][] map)
    {
        var queue = new PriorityQueue<(State state, int steps), int>();
        var visited = new Dictionary<State, int>(new ArrayComparer<Coordinate>()) { [start] = 0 };
        var minimalSteps = int.MaxValue;

        queue.Enqueue((start, 0), Remaining(start));

        while (queue.TryDequeue(out var entry, out _))
        {
            var (state, steps) = entry;
            if (minimalSteps <= steps) continue;
            if (visited.TryGetValue(state, out var best) && best < steps) continue;

            var remaining = Remaining(state);
            if (remaining == 0)
            {
                minimalSteps = Math.Min(minimalSteps, steps);
                continue;
            }

            if (steps + remaining > minimalSteps) continue;

            var nextSteps = steps + 1;
            foreach (var direction in Direction.All)
            {
                if (minimalSteps <= nextSteps) break;

                State next = [.. state.Select(x => Move(map, x, direction))];
                if (visited.TryGetValue(next, out best) && best <= nextSteps) continue;
                visited[next] = nextSteps;

                var nextRemaining = Remaining(next);
                if (nextRemaining == 0)
                {
                    minimalSteps = Math.Min(minimalSteps, nextSteps);
                    continue;
                }

                if (nextSteps + nextRemaining > minimalSteps) continue;

                queue.Enqueue((next, nextSteps), nextSteps + nextRemaining);
            }
        }

        return minimalSteps is int.MaxValue ? -1 : minimalSteps;

        int Remaining(State state) => state.Max(x => distances[x]);
    }

    private static Coordinate Move(char[][] map, Coordinate current, Direction direction)
    {
        var moved = current.Move(direction);
        return map.At(moved) is '#' ? current : moved;
    }
}
