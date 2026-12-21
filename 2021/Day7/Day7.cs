using Xunit;

namespace adventOfCode._2021.Day7;

public class Day7
{
    [Fact]
    public void First()
    {
        var crabs = ParseCrabs();

        Assert.Equal(355764, PossibleDestinations(crabs).Select(x => SimpleCost(crabs, x)).Min());
    }

    [Fact]
    public void Second()
    {
        var crabs = ParseCrabs();

        Assert.Equal(99634572, PossibleDestinations(crabs).Select(x => GrowingCost(crabs, x)).Min());
    }

    private static List<int> ParseCrabs() => InputHelper.GetInputLines()[0].Split(',').Select(int.Parse).ToList();

    private static IEnumerable<int> PossibleDestinations(List<int> c) => Enumerable.Range(c.Min(), c.Max() - c.Min() + 1);

    private static int SimpleCost(List<int> crabs, int d) => crabs.Aggregate(0, (acc, x) => acc + Math.Abs(d - x));

    // 1 + 2 + ... + distance, summed as the indexes of [lower..bigger] like the original
    private static int GrowingCost(List<int> crabs, int d) =>
        crabs.Aggregate(0, (acc, x) => acc + Enumerable.Range(0, Math.Max(x, d) - Math.Min(x, d) + 1).Sum());
}
