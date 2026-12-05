using System.Text.RegularExpressions;
using Xunit;

namespace adventOfCode._2026.Day5;

public class Day5
{
    private const string ExampleInput = "[9] [*9] [/2] [1->9] [oct] [bksp]";
    
    [Fact]
    public void Example()
    {
        var matches = Regex.Matches(ExampleInput, @"(?<=\[).+?(?=\])");
        
        var ops = GetOps(matches);

        HashSet<int> results = [];
        Execute(ops, ref results, 0, 0, static  (len, val, res) =>
        {
            res.Add(val);
            return len >= 3;
        });
        
        Assert.Equal(4268, results.Sum());
    }
    
    [Fact]
    public void Example2()
    {
        var matches = Regex.Matches(ExampleInput, @"(?<=\[).+?(?=\])");
        
        var ops = GetOps(matches);

        HashSet<int> results = [];
        Execute(ops, ref results, 0, 0, static  (len, val, res) =>
        {
            if(val.Length() >= 5) return true;
            return !res.Add(val);
        });
        
        Assert.Equal(35332647, results.Sum());
    }
    
    [Fact]
    public void First()
    {
        var matches = Regex.Matches(InputHelper.GetInput(), @"(?<=\[).+?(?=\])");
        
        var ops = GetOps(matches);
        
        HashSet<int> results = [];
        Execute(ops, ref results, 0, 0, static  (len, val, res) =>
        {
            res.Add(val);
            return len >= 3;
        });
        
        Assert.Equal(18997, results.Sum());
    }
    
    [Fact]
    public void Second()
    {
        var matches = Regex.Matches(InputHelper.GetInput(), @"(?<=\[).+?(?=\])");
        
        var ops = GetOps(matches);

        HashSet<int> results = [];
        Execute(ops, ref results, 0, 0, static  (len, val, res) =>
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

    private static void Execute(Operation[] availableOperations, ref HashSet<int> results, int currentLength, int currentDisplay, Func<int, int, HashSet<int>, bool> stop)
    {
        if(stop(currentLength, currentDisplay, results)) return;

        foreach (var op in availableOperations)
        {
            Execute(availableOperations, ref results, currentLength + 1, op.Apply(currentDisplay),  stop);
        }
    }


    private union Operation(DigitOperation, MultiplyOperation, DivideOperation, ReplaceOperation, OctalOperation, BackspaceOperation)
    {
        private IOperation Op => (IOperation)Value!;

        public int Apply(int value) => Op.Apply(value);
    }

    private readonly record struct DigitOperation(int Value) : IOperation
    {
        public int Apply(int value)
        {
            return value == 0 ? Value : int.Parse($"{value}{Value}");
        }
    }

    private readonly record struct DivideOperation(int Value) : IOperation
    {
        public int Apply(int value)
        {
            return value == 0 ? 0 : value.FloorDiv(Value);
        }
    }

    private readonly record struct MultiplyOperation(int Value) : IOperation
    {
        public int Apply(int value)
        {
            return value == 0 ? 0 : value * Value;
        }
    }

    private readonly record struct ReplaceOperation(int From, int To) : IOperation
    {
        public int Apply(int value)
        {
            return int.Parse(value.ToString().Replace(From.ToString(), To.ToString()));
        }
    }

    private readonly record struct OctalOperation : IOperation
    {
        public int Apply(int value)
        {
            return value <= 7 ? value : int.Parse(Convert.ToString(value, 8));
        }
    }

    private readonly record struct BackspaceOperation : IOperation
    {
        public int Apply(int value)
        {
            return value switch
            {
                < 10 => 0,
                _ => int.Parse(value.ToString()[..^1])
            };
        }
    }

    private interface IOperation
    {
        int Apply(int value);
    }
}