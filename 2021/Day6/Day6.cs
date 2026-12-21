using Xunit;

namespace adventOfCode._2021.Day6;

public class Day6
{
    // shortcut: no Second test - CountNumbers(256, ...) never finishes with this list-based approach (part 2 was unsolved in the original repo)
    [Fact]
    public void First()
    {
        var fishes = InputHelper.GetInputLines()[0].Split(',').Select(int.Parse).ToList();

        Assert.Equal(356190, CountNumbers(80, 0, fishes));
    }

    private static int CountNumbers(int stopAt, int days, List<int> fishes)
    {
        while (days != stopAt)
        {
            var accumulator = new List<int>();
            foreach (var x in fishes)
            {
                if (x == 0)
                {
                    accumulator.Add(9);
                    accumulator.Add(7);
                }
                else
                {
                    accumulator.Add(x);
                }
            }

            fishes = accumulator.Select(x => x - 1).ToList();
            days += 1;
        }

        return fishes.Count;
    }
}
