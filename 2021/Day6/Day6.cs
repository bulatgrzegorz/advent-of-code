using Xunit;

namespace adventOfCode._2021.Day6;

public class Day6
{
    private const string ExampleInput = "3,4,3,1,2";

    [Fact]
    public void Example()
    {
        var sum = CountNumbers(ExampleInput, 256);

        Assert.Equal(26984457539, sum);
    }
    
    [Fact]
    public void First()
    {
        var sum = CountNumbers(InputHelper.GetInput(), 80);

        Assert.Equal(356190, sum);
    }
    
    [Fact]
    public void Second()
    {
        var sum = CountNumbers(InputHelper.GetInput(), 256);

        Assert.Equal(1617359101538, sum);
    }

    private static long CountNumbers(string input, int days)
    {
        return input.Split(',').Select(int.Parse).Sum(i => CountNumbers(i, days, []));
    }

    private static long CountNumbers(int fish, int days, Dictionary<(int f, int d), long> cache)
    {
        if(days == 0) return 1;
        
        if(cache.TryGetValue((fish, days), out var count)) return count;

        if (fish <= 0) 
            return CountNumbers(6, days - 1, cache) + 
                   CountNumbers(8, days - 1, cache);
        
        var result = CountNumbers(fish - 1, days - 1, cache);
        cache.TryAdd((fish - 1, days - 1), result);
        
        return result;
    }
}
