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
        var segments = new List<Segment> { seed };

        long currentLength = seed.Length;
        long step = 1;
        while (start + length - 1 > currentLength)
        {
            segments.Add(new Reference(step - 1, step, currentLength));
            currentLength += step;
            step++;
        }

        return string.Concat(Enumerable.Range(0, length).Select(i => CharAt(segments, start - 1 + i)));
    }

    private static char CharAt(List<Segment> segments, long index)
    {
        var segment = segments.First(x => x.OverallIndex <= index && x.OverallIndex + x.Length > index);

        return segment switch
        {
            string seed => seed[(int)index],
            // copied in reverse: the 1st letter of the reference is the last letter of its source
            Reference reference => CharAt(segments, reference.Start + reference.Length - 1 - (index - reference.OverallIndex)),
            _ => throw new ArgumentOutOfRangeException(nameof(index))
        };
    }

    private static (string Seed, long Start, int Length) Parse(string[] lines)
    {
        var values = lines.Select(x => x.Split(": ")[1]).ToArray();

        return (values[0], long.Parse(values[1]), int.Parse(values[2]));
    }

    private union Segment(string, Reference)
    {
        public long OverallIndex => this switch
        {
            Reference r => r.OverallIndex,
            string => 0
        };

        public long Length => this switch
        {
            Reference r => r.Length,
            string s => s.Length
        };
    }

    private readonly record struct Reference(long Start, long Length, long OverallIndex);
}
