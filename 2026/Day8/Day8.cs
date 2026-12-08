using Xunit;

namespace adventOfCode._2026.Day8;

public class Day8
{
    private const string ExampleInput = """
                                        Seed: abcde
                                        Password start: 60
                                        Password length: 8
                                        """;

    private const long SecondOffset = 100000000000000;

    [Fact]
    public void Example()
    {
        var (seed, start, length) = Parse(ExampleInput.GetExampleInputLines());

        Assert.Equal("dceacbed", GetPassword(seed, start, length));
    }

    [Fact]
    public void First()
    {
        var (seed, start, length) = Parse(InputHelper.GetInputLines());

        Assert.Equal("rdmrwmhvrwbqhvrd", GetPassword(seed, start, length));
    }

    [Fact]
    public void Second()
    {
        var (seed, start, length) = Parse(InputHelper.GetInputLines());

        Assert.Equal("dmbqrvrdmbqhvwrd", GetPassword(seed, start + SecondOffset, length));
    }

    // The string never gets built: every step is stored only as a reference "Length letters from Start, reversed",
    // and each password letter is traced back through those references until it lands in the seed.
    private static string GetPassword(string seed, long start, int length)
    {
        var references = new List<Reference>();

        long currentLength = seed.Length;
        long step = 1;
        while (start + length - 1 > currentLength)
        {
            references.Add(new Reference(step - 1, step, currentLength));
            currentLength += step;
            step++;
        }

        return string.Concat(Enumerable.Range(0, length).Select(i => CharAt(seed, references, start - 1 + i)));
    }

    private static char CharAt(string seed, List<Reference> references, long index)
    {
        //we on initial string
        if (index < seed.Length) return seed[(int)index];

        // references are back to back and sorted by OverallIndex, so the one holding index is the last one starting at or before it
        int low = 0, high = references.Count - 1;
        while (low < high)
        {
            var mid = (low + high + 1) / 2;
            if (references[mid].OverallIndex <= index) low = mid;
            else high = mid - 1;
        }

        // copied in reverse: the 1st letter of the reference is the last letter of its source
        var reference = references[low];
        return CharAt(seed, references, reference.Start + reference.Length - 1 - (index - reference.OverallIndex));
    }

    private static (string Seed, long Start, int Length) Parse(string[] lines)
    {
        var values = lines.Select(x => x.Split(": ")[1]).ToArray();

        return (values[0], long.Parse(values[1]), int.Parse(values[2]));
    }

    private readonly record struct Reference(long Start, long Length, long OverallIndex);
}
