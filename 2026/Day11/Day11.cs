using Xunit;

namespace adventOfCode._2026.Day11;

public class Day11
{
    private const string ExampleInput = """
                                        acc = acc + 48 if acc < 460
                                        acc = 1538 - acc
                                        acc = 2109 - acc if acc > 1055
                                        acc = acc + 513
                                        acc = acc + -8 if acc > 1554
                                        acc = 3937 - acc
                                        acc = 4773 - acc if acc > 2385
                                        acc = acc + 1 if acc > 2380
                                        acc = 4765 - acc if acc < 2382
                                        acc = acc + -1 if acc < 2384
                                        acc = 4769 - acc if acc < 2385
                                        acc = acc + -359
                                        """;

    private const long Infinity = 1L << 62;

    [Fact]
    public void Example()
    {
        var ops = Parse(ExampleInput.GetExampleInputLines());

        Assert.Equal(3545, Execute(ops, 2026));
    }

    [Fact]
    public void First()
    {
        var ops = Parse(InputHelper.GetInputLines());

        Assert.Equal(38347073, Execute(ops, 2026));
    }

    [Fact]
    public void Example2()
    {
        var ops = Parse(ExampleInput.GetExampleInputLines());

        Assert.Equal(40, CountStarts(ops, 2026));
    }

    [Fact]
    public void Second()
    {
        var ops = Parse(InputHelper.GetInputLines());

        Assert.Equal(144549295777798, CountStarts(ops, 2026));
    }

    private static Op[] Parse(string[] lines) => [.. lines.Select(Op.Parse)];

    private static long Execute(Op[] ops, long acc)
    {
        foreach (var op in ops)
        {
            if (op.Matches(acc)) acc = op.Apply(acc);
        }

        return acc;
    }

    private static long CountStarts(Op[] ops, long target)
    {
        List<Interval> intervals = [new(-Infinity, Infinity, 1)];
        foreach (var op in ops)
        {
            intervals = Merge(intervals.SelectMany(op.Apply));
        }

        return intervals.Where(x => x.Contains(target)).Sum(x => x.Count);
    }

    //int (-inf, 507, 1)
    //int (460, inf, 1)
    // =>
    // (-inf, 459, 1), (460, 507, 2), (508, inf, 1)
    private static List<Interval> Merge(IEnumerable<Interval> intervals)
    {
        var changes = new SortedDictionary<long, long>();
        foreach (var (from, to, count) in intervals)
        {
            changes[from] = changes.GetValueOrDefault(from) + count;
            changes[to + 1] = changes.GetValueOrDefault(to + 1) - count;
        }

        var merged = new List<Interval>();
        long current = 0, start = 0;
        foreach (var (at, change) in changes)
        {
            if (current != 0) merged.Add(new Interval(start, at - 1, current));
            (current, start) = (current + change, at);
        }

        return merged;
    }

    private readonly record struct Interval(long From, long To, long Count)
    {
        public bool Contains(long value) => From <= value && value <= To;
    }

    private readonly record struct Op(int Mul, long Num, long Min, long Max)
    {
        // "acc = acc + 48 if acc < 460"     -> Mul 1, Num 48, [long.MinValue, 459]
        // "acc = 2109 - acc if acc > 1055"  -> Mul -1, Num 2109, [1056, long.MaxValue]
        // "acc = 1538 - acc"                -> Mul -1, Num 1538, [long.MinValue, long.MaxValue]
        public static Op Parse(string line)
        {
            var parts = line.Split(' ');
            var (mul, num) = parts[2] is "acc" ? (1, long.Parse(parts[4])) : (-1, long.Parse(parts[2]));

            return parts switch
            {
                [.., "<", var limit] => new Op(mul, num, long.MinValue, long.Parse(limit) - 1),
                [.., ">", var limit] => new Op(mul, num, long.Parse(limit) + 1, long.MaxValue),
                _ => new Op(mul, num, long.MinValue, long.MaxValue)
            };
        }

        public bool Matches(long acc) => Min <= acc && acc <= Max;

        public long Apply(long acc) => Mul * acc + Num;

        public IEnumerable<Interval> Apply(Interval interval)
        {
            var (from, to) = (Math.Max(interval.From, Min), Math.Min(interval.To, Max));
            if (from <= to) yield return interval with { From = Math.Min(Apply(from), Apply(to)), To = Math.Max(Apply(from), Apply(to)) };

            if (interval.From < Min) yield return interval with { To = Math.Min(interval.To, Min - 1) };
            if (interval.To > Max) yield return interval with { From = Math.Max(interval.From, Max + 1) };
        }
    }
}
