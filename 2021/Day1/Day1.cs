using Xunit;

namespace adventOfCode._2021.Day1;

public class Day1
{
    [Fact]
    public void First()
    {
        var input = InputHelper.ReadInputLines().Select(int.Parse).ToList();

        Assert.Equal(1655, CountBiggerThenPrevious(input));
    }

    [Fact]
    public void Second()
    {
        var input = InputHelper.ReadInputLines().Select(int.Parse).ToList();

        var windowSums = input.Zip(input.Skip(1), input.Skip(2)).Select(x => x.First + x.Second + x.Third).ToList();

        Assert.Equal(1683, CountBiggerThenPrevious(windowSums));
    }

    private static int CountBiggerThenPrevious(List<int> l) => l.Zip(l.Skip(1)).Count(x => x.First < x.Second);
}
