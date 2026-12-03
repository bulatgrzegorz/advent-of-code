using Xunit;

namespace adventOfCode._2024.Day8;

public class Day8
{
    private const string ExampleInput = """
                                        ............
                                        ........0...
                                        .....0......
                                        .......0....
                                        ....0.......
                                        ......A.....
                                        ............
                                        ............
                                        ........A...
                                        .........A..
                                        ............
                                        ............
                                        """;
    
    [Fact]
    public void Example()
    {
        var positions = GetAllPositions(ExampleInput.GetExampleInputLines());
        
        var antinodes = GetAntinodesFirst(positions.rows, positions.cols, positions.symbols);
    
        Assert.Equal(14, antinodes.Count);
    }
    
    [Fact]
    public void First()
    {
        var positions = GetAllPositions(InputHelper.GetInputLines());
        
        var antinodes = GetAntinodesFirst(positions.rows, positions.cols, positions.symbols);

        Assert.Equal(341, antinodes.Count);
    }

    [Fact]
    public void Second()
    {
        var positions = GetAllPositions(InputHelper.GetInputLines());

        var antinodes = GetAntinodesSecond(positions.rows, positions.cols, positions.symbols);
    
        Assert.Equal(1134, antinodes.Count);
    }
    
    private static HashSet<Coordinate> GetAntinodesFirst(int rows, int cols, ILookup<char, Coordinate> symbols)
    {
        var antinodes = new HashSet<Coordinate>();
        foreach (var symbol in symbols)
        {
            foreach (var (x, y) in symbol.Pairs())
            {
                var x1 = 2*x - y;
                if (x1.IsInBounds(rows, cols)) antinodes.Add(x1);
                
                var x2 = 2*y - x;
                if (x2.IsInBounds(rows, cols)) antinodes.Add(x2);
            }
        }

        return antinodes;
    }
    
    private static HashSet<Coordinate> GetAntinodesSecond(int rows, int cols, ILookup<char, Coordinate> symbols)
    {
        var antinodes = new HashSet<Coordinate>();
        foreach (var symbol in symbols)
        {
            foreach (var (x, y) in symbol.Pairs())
            {
                antinodes.Add(x);
                antinodes.Add(y);
                var k = 1;
                while (true)
                {
                    var r = (k + 1) * x - k*y;
                    if(r.IsInBounds(rows, cols)) antinodes.Add(r);
                    else break;

                    k++;
                }
                
                k = 1;
                while (true)
                {
                    var r = (k + 1) * y - k*x;
                    if(r.IsInBounds(rows, cols)) antinodes.Add(r);
                    else break;

                    k++;
                }
            }
        }

        return antinodes;
    }

    private (int rows, int cols, ILookup<char, Coordinate> symbols) GetAllPositions(string[] input)
    {
        var map = input.ToGrid();

        var symbols = new List<(char symbol, Coordinate position)>();
        var rows = map.Length;
        var cols = map[0].Length;

        for (var r = 0; r < rows; r++)
        {
            for (var c = 0; c < cols; c++)
            {
                var symbol = map[r][c];
                if(symbol == '.') continue;
                symbols.Add((symbol, new Coordinate(r, c)));
            }
        }
        
        return (rows, cols, symbols.ToLookup(x => x.symbol, x => x.position));
    }
}