using Xunit;

namespace adventOfCode._2021.Day2;

public class Day2
{
    [Fact]
    public void First()
    {
        var (x, y) = ParseInstructions().Aggregate((0, 0), (pos, i) => Move1(pos, i.instruction, i.n));

        Assert.Equal(2039912, x * y);
    }

    [Fact]
    public void Second()
    {
        var (x, y, _) = ParseInstructions().Aggregate((0, 0, 0), (pos, i) => Move2(pos, i.instruction, i.n));

        Assert.Equal(1942068080, x * y);
    }

    private static IEnumerable<(string instruction, int n)> ParseInstructions() =>
        InputHelper.ReadInputLines().Select(x => x.Split(' ')).Select(x => (x[0], int.Parse(x[1])));

    private static (int x, int y) Move1((int x, int y) pos, string instruction, int n) => instruction switch
    {
        "forward" => (pos.x + n, pos.y),
        "up" => (pos.x, pos.y - n),
        "down" => (pos.x, pos.y + n),
        _ => throw new ArgumentException("Not supported instruction")
    };

    private static (int x, int y, int aim) Move2((int x, int y, int aim) pos, string instruction, int n) => instruction switch
    {
        "forward" => (pos.x + n, pos.y + pos.aim * n, pos.aim),
        "up" => (pos.x, pos.y, pos.aim - n),
        "down" => (pos.x, pos.y, pos.aim + n),
        _ => throw new ArgumentException("Not supported instruction")
    };
}
