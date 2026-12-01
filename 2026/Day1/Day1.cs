using Xunit;

namespace adventOfCode._2026.Day1;

public class Day1
{
    private const string ExampleInput = """
                                        57
                                        57
                                        55
                                        57
                                        76
                                        78
                                        57
                                        45
                                        43
                                        78
                                        43
                                        76
                                        43
                                        78
                                        57
                                        45
                                        57
                                        76
                                        43
                                        43
                                        76
                                        """;
    [Fact]
    public void Example()
    {
        var input = ExampleInput.Split(Environment.NewLine);

        var result = input
            .Select(int.Parse)
            .GroupBy(x => x)
            .OrderByDescending(z => z.Count())
            .Take(3)
            .Select(x => x.Key)
            .Mul();

        Assert.Equal(186276, result);
    }
    
    [Fact]
    public void First()
    {
        var input = InputHelper.ReadInputLines();

        var result = input
            .Select(int.Parse)
            .GroupBy(x => x)
            .OrderByDescending(z => z.Count())
            .Take(3)
            .Select(x => x.Key)
            .Mul();

        Assert.Equal(52416072, result);
    }
    
    [Fact]
    public void Second()
    {
        var input = InputHelper.ReadInputLines();

        var result = input
            .Select(int.Parse)
            .GroupBy(x => x)
            .OrderBy(z => z.Count())
            .Take(3)
            .Select(x => x.Key)
            .Mul();

        Assert.Equal(186276, result);
    }
}