using System.Numerics;

namespace adventOfCode;

public static class Extensions
{
    extension(int value)
    {
        public int FloorDiv(int b)
        {
            var q = value / b;
            var r = value % b;

            return r != 0 && value < 0 != (b < 0) ? q - 1 : q;
        }
        
        public double Length() => Math.Floor(Math.Log10(value) + 1);
    }
    
    extension<T>(IEnumerable<T> array) where T : INumber<T>
    {
        public T Mul()
        {
            return array.Aggregate(T.MultiplicativeIdentity, (current, t) => current * t);
        }
    }

    extension<T>(IEnumerable<T> source)
    {
        // Every unordered pair once: (a, b) where a comes before b.
        public IEnumerable<(T First, T Second)> Pairs()
        {
            var items = source.ToArray();
            for (var i = 0; i < items.Length; i++)
            {
                for (var j = i + 1; j < items.Length; j++)
                {
                    yield return (items[i], items[j]);
                }
            }
        }

        // Both (a, b) and (b, a) for every two elements that are not equal.
        public IEnumerable<(T First, T Second)> OrderedPairs()
        {
            var items = source.ToArray();
            foreach (var first in items)
            {
                foreach (var second in items)
                {
                    if (!EqualityComparer<T>.Default.Equals(first, second)) yield return (first, second);
                }
            }
        }
    }

    extension<T>(T value) where T : INumber<T>
    {
        // Remainder that is never negative: (-1).Mod(5) == 4.
        public T Mod(T modulus)
        {
            var remainder = value % modulus;
            return remainder < T.Zero ? remainder + modulus : remainder;
        }
    }
}
