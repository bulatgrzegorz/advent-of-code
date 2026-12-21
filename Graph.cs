using System.Numerics;
using System.Runtime.InteropServices;

namespace adventOfCode;

public static class Graph
{
    // Distance to the first node matching isTarget, or 0 when none is reachable.
    public static TDistance Dijkstra<TNode, TDistance>(TNode start, Func<TNode, bool> isTarget,
        Func<TNode, IEnumerable<(TNode Node, TDistance Distance)>> neighbours)
        where TNode : notnull where TDistance : INumber<TDistance>
    {
        var queue = new PriorityQueue<TNode, TDistance>();
        var distances = new Dictionary<TNode, TDistance> { [start] = TDistance.Zero };

        queue.Enqueue(start, TDistance.Zero);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            var currentDistance = distances[current];

            if (isTarget(current)) return currentDistance;

            foreach (var (node, distance) in neighbours(current))
            {
                ref var nodeDistance = ref CollectionsMarshal.GetValueRefOrAddDefault(distances, node, out var existed);
                var newDistance = currentDistance + distance;

                if (existed && newDistance >= nodeDistance) continue;

                nodeDistance = newDistance;
                queue.Remove(node, out _, out _);
                queue.Enqueue(node, newDistance);
            }
        }

        return TDistance.Zero;
    }

    public static int BreadthFirstSearch<TNode>(TNode start, Func<TNode, bool> isTarget, Func<TNode, IEnumerable<TNode>> neighbours)
        where TNode : notnull
    {
        var visited = new HashSet<TNode>();
        var queue = new Queue<(TNode node, int distance)>();

        queue.Enqueue((start, 0));

        while (queue.Count > 0)
        {
            var (node, distance) = queue.Dequeue();

            if (!visited.Add(node)) continue;

            foreach (var neighbour in neighbours(node))
            {
                if(isTarget(neighbour)) return distance + 1;
                queue.Enqueue((neighbour, distance + 1));
            }
        }

        return -1;
    }
    
    // Distance from start to every reachable node.
    public static Dictionary<TNode, int> BreadthFirstDistances<TNode>(TNode[] start, Func<TNode, IEnumerable<TNode>> neighbours)
        where TNode : notnull
    {
        var distances = new Dictionary<TNode, int>();
        var queue = new Queue<TNode>();
        foreach (var node in start)
        {
            distances[node] = 0;
            queue.Enqueue(node);
        }

        while (queue.TryDequeue(out var node))
        {
            foreach (var neighbour in neighbours(node))
            {
                if (distances.TryAdd(neighbour, distances[node] + 1)) queue.Enqueue(neighbour);
            }
        }

        return distances;
    }
}
