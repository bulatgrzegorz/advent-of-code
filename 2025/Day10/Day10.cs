using System.Buffers.Binary;
using System.Collections;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Text;
using System.Text.RegularExpressions;
using Xunit;

namespace adventOfCode._2025.Day10;

public class Day10
{
    private const string ExampleInput = """
                                        [.##.] (3) (1,3) (2) (2,3) (0,2) (0,1) {3,5,4,7}
                                        [...#.] (0,2,3,4) (2,3) (0,4) (0,1,2) (1,2,3,4) {7,5,12,7,2}
                                        [.###.#] (0,1,2,3,4) (0,3,4) (0,1,2,4,5) (1,2) {10,11,11,5,10,5}
                                        """;

    [Fact]
    public void First()
    {
        // var lines = ExampleInput.GetExampleInputLines();
        var lines = InputHelper.GetInputLines();

        var result = 0;
        
        var m = lines.Select(x => Regex.Matches(x, @"\[([\.#]+)\]|\(([\d,]+)\)|\{([\d,]+)\}"));
        foreach (var match in m)
        {
            var mask = MaskToBitArray(match[0].Groups[1].ValueSpan);
            PrintBitArray(mask);
            var toggles = match.ToArray()[1..^1].Select(x => x.Groups[2].Value.Split(',').Select(int.Parse))
                .Select(x => TogglesToBitArray(mask.Length, x))
                .ToArray();

            foreach (var toggle in toggles)
            {
                PrintBitArray(toggle);
            }

            BitArray[] start = [new(mask.Length)];

            var generation = 1;
            while (true)
            {
                start = ApplyToggles(start, toggles).ToArray();

                // Console.WriteLine();
                // for (int i = 0; i < start.Length; i++)
                // {
                //     Console.WriteLine($"[{i}]: {PrintBitArray2(start[i])}");
                // }
                //
                if(start.Any(x =>
                   {
                       var r = x.Xor(mask);
                       var iss = !r.HasAnySet();
                       x.Xor(mask);
                       return iss;
                   })) break;
                
                generation++;
            }
            
            result += generation;
        }
        
        Assert.Equal(4759930955, result);
    }
    
    [Fact]
    public void Second()
    {
        // var lines = ExampleInput.GetExampleInputLines();
        var lines = InputHelper.GetInputLines();

        var result = 0;
        
        var m = lines.Select(x => Regex.Matches(x, @"\[([\.#]+)\]|\(([\d,]+)\)|\{([\d,]+)\}"));

        var i = 0;

        var bb = m.Select(x => x[^1].Groups[^1].Value.Split(',').Length).Max();
        
        foreach (var match in m)
        {
            i++;
            var joltageNums = match[^1].Groups[^1].Value.Split(',').Select(int.Parse).ToArray();
            
            var buttons = match.ToArray()[1..^1].Select(x => x.Groups[2].Value.Split(',').Select(int.Parse))
                .Select(x => ButtonToArrayMask(joltageNums.Length, x))
                .ToArray();
            
            var start = new int [joltageNums.Length];

            var generation = 1;
            var left = joltageNums;
            while (true)
            {
                var fromLower = left.Index().Where(x => x.Item > 0).OrderBy(x => x.Item).ToArray();
                if(!fromLower.Any()) break;

                var (index, item) = fromLower.First();
                
                var zeros = left.Index().Where(x => x.Item == 0).Select(x => x.Index).ToHashSet();
                var button = buttons
                    .Where(x => zeros.All(z => x[z] == 0))
                    .Where(x => x[index] == 1).OrderByDescending(x => x.Sum())
                    .First();
                
                start.Add(button, item);
                 
                left = joltageNums.Subtract(start);
            }

            
            result += generation;
        }
        
        Assert.Equal(4759930955, result);
    }

    private bool DoesNotExceed(int[] ints, int[] joltageNums)
    {
        return !ints.Where((t, i) => joltageNums[i] < t).Any();
    }

    private static IEnumerable<int[]> ApplyJoltage(IEnumerable<int[]> starts, int[][] buttons)
    {
        return
            from start in starts
            from button in buttons
            select ApplyJoltage(start, button);
    }
    
    private static int[] ApplyJoltage(int[] start, int[] button)
    {
        var copy = new int[start.Length];
        start.CopyTo(copy);
        for (var i = 0; i < button.Length; i++)
        {
            if (button[i] == 1) copy[i]++;
        }
        
        return copy;
    }

    private static IEnumerable<BitArray> ApplyToggles(IEnumerable<BitArray> starts, BitArray[] toggles)
    {
        return
            from start in starts
            from toggle in toggles
            select ((BitArray)start.Clone()).Xor(toggle);
    }
    
    private int[] ButtonToArrayMask(int maskLength, IEnumerable<int> button)
    {
        var bitArray = new int[maskLength];
        foreach (var x in button)
        {
            bitArray[x] = 1;
        }
        
        return bitArray;
    }
    
    private BitArray TogglesToBitArray(int maskLength, IEnumerable<int> toggles)
    {
        var bitArray = new BitArray(maskLength);
        foreach (var toggle in toggles)
        {
            bitArray[toggle] = true;
        }
        
        return bitArray;
    }

    private BitArray MaskToBitArray(ReadOnlySpan<char> input)
    {
        var bitArray = new BitArray(input.Length);
        for (var i = 0; i < input.Length; i++)
        {
            bitArray[i] = input[i] != '.';
        }
        
        return bitArray;
    }

    private void PrintBitArray(BitArray bitArray)
    {
        foreach (bool b in bitArray)
        {
            Console.Write(b ? '#' : '.');
        }

        Console.WriteLine();
    }
    
    private string PrintBitArray2(BitArray bitArray)
    {
        var sb = new StringBuilder();
        foreach (bool b in bitArray)
        {
            sb.Append(b ? '#' : '.');
        }

        return sb.ToString();
    }
}

public static class Extensions
{
    extension<T>(T[] num) where T : INumber<T>
    {
        public void Mul(T value)
        {
            for (var i = 0; i < num.Length; i++)
            {
                num[i] *= value;
            }
        }
        
        public void Add(T[] other)
        {
            if (num.Length != other.Length) throw new NotSupportedException();
            for (var i = 0; i < num.Length; i++)
            {
                num[i] += other[i];
            }
        }
        
        public T[] Subtract(T[] other)
        {
            if (num.Length != other.Length) throw new NotSupportedException();
            
            var result = new T[num.Length];
            for (var i = 0; i < num.Length; i++)
            {
                result[i] = num[i] - other[i];
            }

            return result;
        }
        
        public void Add(T[] other, T multiplier)
        {
            if (num.Length != other.Length) throw new NotSupportedException();
            for (var i = 0; i < num.Length; i++)
            {
                num[i] += other[i] * multiplier;
            }
        }
    }
}