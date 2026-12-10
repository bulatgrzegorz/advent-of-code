namespace adventOfCode;

public sealed class ArrayComparer<T> : IEqualityComparer<T[]>
    where T : struct
{
    public bool Equals(T[]? x, T[]? y)
    {
        if (ReferenceEquals(x, y))
            return true;

        if (x is null || y is null)
            return false;

        return x.AsSpan().SequenceEqual(y);
    }

    public int GetHashCode(T[] obj)
    {
        var hash = new HashCode();

        foreach (var item in obj)
            hash.Add(item);

        return hash.ToHashCode();
    }
}