using Xunit;

namespace adventOfCode._2026.Day7;

public class Day7
{
    private const string ExampleInput = """
                                        A is at 10606,13707
                                        B is +17,-161 from A
                                        C is -91,+60 from D
                                        E is at 10379,13888
                                        G is +0,-0 from H
                                        SHOVEL is between F and C
                                        F is at 9960,13817
                                        D is between E and B
                                        """;

    [Fact]
    public void Example()
    {
        var inputLines = ExampleInput.GetExampleInputLines();

        var equations = Solve(GetInstructions(inputLines));

        Assert.Equal((10185, 13797), equations["SHOVEL"].Value);
    }

    [Fact]
    public void First()
    {
        var inputLines = InputHelper.GetInputLines();

        var equations = Solve(GetInstructions(inputLines));

        Assert.Equal((15794, 14080), equations["SHOVEL"].Value);
    }

    [Fact]
    public void Second()
    {
        var inputLines = InputHelper.GetInputLines();

        var equations = Solve(GetInstructions(inputLines));

        Assert.Equal((11968, 14206), equations["X"].Value);
    }

    // Every line is an equation; we add them one by one and keep each address's equation as simple as possible (Gauss-Jordan elimination).
    // Result: address -> equation for it, e.g. "D" -> D = (10501, 13717), or "G" -> G - H = (0, 0) when there is not enough information.
    private static Dictionary<string, Equation> Solve(Instruction[] instructions)
    {
        var equations = new Dictionary<string, Equation>();

        foreach (var instruction in instructions)
        {
            var equation = instruction.ToEquation();

            // 1. put in what we already know
            //    "D is between E and B": 2D - E - B = (0, 0),
            //    "E = (10379, 13888)"
            //    "B = (10623, 13546)"
            //      -> 2D = (21002, 27434)
            foreach (var known in equation.Coeffs.Keys.ToList())
                if (equations.TryGetValue(known, out var knownEquation) && equation.Coeffs.TryGetValue(known, out var times))
                    equation = equation.Minus(knownEquation, times);

            // the line said nothing new, every address in it was already covered
            if (equation.Coeffs.Count == 0) continue;

            // 2. solve it for one address (the largest coefficient keeps doubles accurate)
            //    2D = (21002, 27434) -> D = (10501, 13717)
            var address = equation.Coeffs.MaxBy(x => Math.Abs(x.Value)).Key;
            equation = equation.Divide(equation.Coeffs[address]);

            // 3. put it into older equations
            //    "C is -91,+60 from D": C - D = (-91, 60), with D = (10501, 13717) -> C = (10410, 13777)
            foreach (var older in equations.Keys.ToList())
                if (equations[older].Coeffs.TryGetValue(address, out var times))
                    equations[older] = equations[older].Minus(equation, times);

            equations[address] = equation;
        }

        return equations;
    }

    private static Instruction[] GetInstructions(string[] inputLines)
    {
        var instructions = new List<Instruction>();
        foreach (var inputLine in inputLines)
        {
            Instruction inst = inputLine switch
            {
                _ when inputLine.Split(" is at ") is [var ad, var pos] => new Location(ad, Position.Parse(pos)),
                _ when inputLine.Split(" from ") is [var first, var fromAd] => Reference.Parse(first, fromAd),
                _ when inputLine.Split(" is between ") is [var address, var second] => Between.Parse(address, second),
                _ => throw new ArgumentOutOfRangeException()
            };

            instructions.Add(inst);
        }

        return [.. instructions];
    }

    private union Instruction(Location, Reference, Between)
    {
        public Equation ToEquation() => this switch
        {
            Location x => x.ToEquation(),
            Reference x => x.ToEquation(),
            Between x => x.ToEquation()
        };
    }

    private readonly record struct Location(string Address, Position Position)
    {
        // "A is at 10606,13707" -> A = (10606, 13707)
        public Equation ToEquation() => new(new() { [Address] = 1 }, Position.X, Position.Y);
    }

    private readonly record struct Reference(string Address, Position Position, string From)
    {
        // "B is +17,-161 from A" -> B - A = (17, -161)
        public Equation ToEquation() => new(new() { [Address] = 1, [From] = -1 }, Position.X, Position.Y);

        public static Reference Parse(string firstPart, string fromAddress)
        {
            return firstPart.Split(" is ") is [var from, var pos] ? new Reference(from, Position.Parse(pos), fromAddress) : throw new FormatException();
        }
    }

    private readonly record struct Between(string Address, string Start, string End)
    {
        // "D is between E and B" -> D = (E + B) / 2 -> 2D - E - B = (0, 0)
        public Equation ToEquation() => new(new() { [Address] = 2, [Start] = -1, [End] = -1 }, 0, 0);

        public static Between Parse(string address, string second)
        {
            return second.Split(" and ") is [var from, var to] ? new Between(address, from, to) : throw new FormatException();
        }
    }

    // Coeffs * addresses = (X, Y), e.g. 2D - E - B = (0, 0) -> Coeffs { D: 2, E: -1, B: -1 }, X = 0, Y = 0
    private readonly record struct Equation(Dictionary<string, double> Coeffs, double X, double Y)
    {
        // this - times * other, e.g. (2D - E - B = (0, 0)) - (-1) * (E = (10379, 13888)) -> 2D - B = (10379, 13888)
        public Equation Minus(Equation other, double times)
        {
            var coeffs = new Dictionary<string, double>(Coeffs);
            foreach (var (address, value) in other.Coeffs)
            {
                var n = coeffs.GetValueOrDefault(address) - times * value;
                if (Math.Abs(n) < 1e-9) coeffs.Remove(address); // doubles never hit exact 0
                else coeffs[address] = n;
            }

            return new Equation(coeffs, X - times * other.X, Y - times * other.Y);
        }

        // 2D = (21002, 27434) divided by 2 -> D = (10501, 13717)
        public Equation Divide(double by) => new(Coeffs.ToDictionary(x => x.Key, x => x.Value / by), X / by, Y / by);

        // D = (10501, 13717) has only D left -> known; G - H = (0, 0) still has H -> unknown
        public Position Value => Coeffs.Count == 1
            ? new((int)Math.Round(X), (int)Math.Round(Y))
            : throw new InvalidOperationException($"Not enough information, still depends on {string.Join(", ", Coeffs.Keys)}");
    }

    public readonly record struct Position(int X, int Y)
    {
        public static Position Parse(string value)
        {
            return value.Split(',') is [var x, var y] ? new Position(int.Parse(x.TrimStart('+')), int.Parse(y.TrimStart('+'))) : throw new FormatException();
        }

        public static implicit operator Position((int x, int y) v) => new (v.x, v.y);
    }
}
