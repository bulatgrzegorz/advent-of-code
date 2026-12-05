using System.Text.RegularExpressions;
using Xunit;

namespace adventOfCode._2026.Day5;

public partial class Day5
{
    private const string ExampleInput = "[9] [*9] [/2] [1->9] [oct] [bksp]";
    
    [Fact]
    public void Example()
    {
        var matches = InputRegex.Matches(ExampleInput);
        
        var ops = GetOps(matches);

        HashSet<int> results = [];
        Execute(ops, results, 0, 0, static  (len, val, res) =>
        {
            res.Add(val);
            return len >= 3;
        });
        
        Assert.Equal(4268, results.Sum());
    }
    
    [Fact]
    public void Example2()
    {
        var matches = InputRegex.Matches(ExampleInput);
        
        var ops = GetOps(matches);

        HashSet<int> results = [];
        Execute(ops, results, 0, 0, static  (_, val, res) =>
        {
            if(val.Length() >= 5) return true;
            return !res.Add(val);
        });
        
        Assert.Equal(35332647, results.Sum());
    }
    
    [Fact]
    public void First()
    {
        var matches = InputRegex.Matches(InputHelper.GetInput());
        
        var ops = GetOps(matches);
        
        HashSet<int> results = [];
        Execute(ops, results, 0, 0, static  (len, val, res) =>
        {
            res.Add(val);
            return len >= 3;
        });
        
        Assert.Equal(18997, results.Sum());
    }
    
    [Fact]
    public void Second()
    {
        var matches = InputRegex.Matches(InputHelper.GetInput());
        
        var ops = GetOps(matches);

        HashSet<int> results = [];
        Execute(ops, results, 0, 0, static  (_, val, res) =>
        {
            if(val.Length() >= 5) return true;
            return !res.Add(val);
        });
        
        Assert.Equal(41593922, results.Sum());
    }

    private static Operation[] GetOps(MatchCollection matches)
    {
        var ops = new Operation[matches.Count];
        for (var i = 0; i < matches.Count; i++)
        {
            var match = matches[i];
            Operation op = match.Value switch
            {
                "oct" => new OctalOperation(),
                "bksp" => new BackspaceOperation(),
                var x when x.Split("->") is [var from, var to] => new ReplaceOperation(int.Parse(from), int.Parse(to)),
                var x when x.StartsWith('/') => new DivideOperation(int.Parse(x[1..])),
                var x when x.StartsWith('*') => new MultiplyOperation(int.Parse(x[1..])),
                var x when int.TryParse(x, out var d) => new DigitOperation(d),
                _ => throw new ArgumentException()
            };
            
            ops[i] = op;
        }

        return ops;
    }

    private static void Execute(Operation[] availableOperations, HashSet<int> results, int currentLength, int currentDisplay, Func<int, int, HashSet<int>, bool> stop)
    {
        if(stop(currentLength, currentDisplay, results)) return;

        foreach (var op in availableOperations)
        {
            Execute(availableOperations, results, currentLength + 1, op.Apply(currentDisplay),  stop);
        }
    }

    private union Operation(DigitOperation, MultiplyOperation, DivideOperation, ReplaceOperation, OctalOperation, BackspaceOperation)
    {
        public int Apply(int value) => this switch
        {
            DigitOperation op => value * 10 + op.Value,
            MultiplyOperation op => value == 0 ? 0 : value * op.Value,
            DivideOperation op => value == 0 ? 0 : value.FloorDiv(op.Value),
            ReplaceOperation op => ReplaceDigit(value, op.From, op.To),
            OctalOperation => value <= 7 ? value : int.Parse(Convert.ToString(value, 8)),
            BackspaceOperation => value / 10
        };

        private static int ReplaceDigit(int value, int from, int to)
        {
            if (value == 0) return from == 0 ? to : 0;

            var result = 0;
            for (var place = 1; value > 0; value /= 10, place *= 10)
            {
                var digit = value % 10;
                result += (digit == from ? to : digit) * place;
            }

            return result;
        }
    }

    private readonly record struct DigitOperation(int Value);
    private readonly record struct DivideOperation(int Value);
    private readonly record struct MultiplyOperation(int Value);
    private readonly record struct ReplaceOperation(int From, int To);
    private readonly record struct OctalOperation;
    private readonly record struct BackspaceOperation;

    [GeneratedRegex(@"(?<=\[).+?(?=\])")]
    private static partial Regex InputRegex { get; }
}