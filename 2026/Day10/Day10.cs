using Xunit;

namespace adventOfCode._2026.Day10;

public class Day10
{
    private static string Separator = Environment.NewLine + Environment.NewLine;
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
}
