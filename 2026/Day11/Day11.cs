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

    private static Op[] Parse(string[] lines) => [.. lines.Select(Op.Parse)];

    private static long Execute(Op[] ops, long acc)
    {
        foreach (var op in ops)
        {
            if (op.Matches(acc)) acc = op.Apply(acc);
        }

        return acc;
    }

    // acc = Mul * acc + Num, but only when acc is in [Min, Max]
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
    }
}
