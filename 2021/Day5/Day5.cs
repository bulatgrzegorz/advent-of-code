using Xunit;

namespace adventOfCode._2021.Day5;

public class Day5
{
    [Fact]
    public void First()
    {
        Assert.Equal(6572, CountPoints(AllPointsPart1));
    }

    [Fact]
    public void Second()
    {
        Assert.Equal(21466, CountPoints(AllPointsPart2));
    }

    private static (int x, int y) ParsePosition(string s)
    {
        var cor = s.Split(',');
        return (int.Parse(cor[0]), int.Parse(cor[1]));
    }

    private static ((int x, int y) pos1, (int x, int y) pos2) ParseLine(string s)
    {
        var pos = s.Split(" -> ");
        return (ParsePosition(pos[0]), ParsePosition(pos[1]));
    }

    private static int CompareToInt(int x, int y) => x < y ? x + 1 : x == y ? x : x - 1;

    private static List<(int x, int y)> AllPointsPart1(((int x, int y) pos1, (int x, int y) pos2) line)
    {
        var ((x, y), (k, l)) = line;
        var points = new List<(int x, int y)>();
        while (true)
        {
            if (x == k && y == l)
            {
                points.Add((x, y));
                return points;
            }

            if (x != k && y != l)
            {
                return points;
            }

            points.Add((x, y));
            (x, y) = (CompareToInt(x, k), CompareToInt(y, l));
        }
    }

    private static List<(int x, int y)> AllPointsPart2(((int x, int y) pos1, (int x, int y) pos2) line)
    {
        var ((x, y), (k, l)) = line;
        var points = new List<(int x, int y)>();
        while (true)
        {
            points.Add((x, y));
            if (x == k && y == l)
            {
                return points;
            }

            (x, y) = (CompareToInt(x, k), CompareToInt(y, l));
        }
    }

    private static int CountPoints(Func<((int x, int y), (int x, int y)), List<(int x, int y)>> f) =>
        InputHelper.ReadInputLines()
            .Select(ParseLine)
            .SelectMany(f)
            .CountBy(x => x)
            .Count(x => x.Value > 1);
}
