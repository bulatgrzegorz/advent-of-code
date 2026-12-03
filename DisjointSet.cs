namespace adventOfCode;

// Union-find over 0..size-1 with union by rank and path halving.
public sealed class DisjointSet(int size)
{
    private readonly int[] _parent = [..Enumerable.Range(0, size)];
    private readonly int[] _rank = new int[size];

    public int Find(int x)
    {
        while (_parent[x] != x)
        {
            _parent[x] = _parent[_parent[x]];
            x = _parent[x];
        }

        return x;
    }

    // False when x and y were already in the same set.
    public bool Union(int x, int y)
    {
        var (rx, ry) = (Find(x), Find(y));
        if (rx == ry) return false;

        if (_rank[rx] < _rank[ry]) _parent[rx] = ry;
        else if (_rank[rx] > _rank[ry]) _parent[ry] = rx;
        else
        {
            _parent[ry] = rx;
            _rank[rx]++;
        }

        return true;
    }
}
