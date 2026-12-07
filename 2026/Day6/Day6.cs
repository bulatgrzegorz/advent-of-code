using Xunit;

namespace adventOfCode._2026.Day6;

public class Day6
{
    private const string ExampleInput = """
                                        7-8
                                        6-9,8
                                        1-4,6
                                        5-7,6,2
                                        9-2,4
                                        3-1
                                        8-3
                                        """;

    [Fact]
    public void First()
    {
        var connections = BuildConnections(InputHelper.GetInputLines());

        // peel the perimeter (corners have 2 links, edges 3) until only the middle light is left
        while (connections.Count > 1)
        {
            var perimeter = connections.Where(x => x.Value.Count <= 3).Select(x => x.Key).ToHashSet();
            foreach (var id in perimeter) connections.Remove(id);
            foreach (var links in connections.Values) links.RemoveAll(perimeter.Contains);
        }

        Assert.Equal("246", connections.Single().Key);
    }

    [Fact]
    public void Second()
    {
        var connections = BuildConnections(InputHelper.GetInputLines());
        HashSet<string> visited = [];

        var corner = connections.First(x => x.Value.Count == 2).Key;
        var root = new Node(corner, (0, 0));
        var current = root;

        // peel L-shapes: corner (k,k), left arm (k,k+n), right arm (k+n,k), then next corner (k+1,k+1)
        while (Unvisited(corner).ToArray() is [var first, var second])
        {
            visited.Add(corner);

            // an arm stays on the side of the previous L it touches; the first L picks its sides freely
            var firstIsLeft = root.SearchNeighbor(connections[first])?.Position.IsLefty ?? true;
            var secondIsLeft = root.SearchNeighbor(connections[second])?.Position.IsLefty ?? false;
            var nextCorner = Unvisited(first).Intersect(Unvisited(second)).Single();

            WalkArm(current, first, firstIsLeft, nextCorner);
            WalkArm(current, second, secondIsLeft, nextCorner);

            var left = current.Left!;
            current = left.Right = new Node(nextCorner, left.Position.Right());
            corner = nextCorner;
        }

        var result = Position.Transform(
            root.Search("1")!.Position,
            root.Search("2")!.Position,
            root.Search("3")!.Position,
            (47, 30),
            (29, 59),
            (56, 35),
            root.Search("2026")!.Position);

        Assert.Equal(new Position(46, 38), result);

        IEnumerable<string> Unvisited(string id) => connections[id].Where(x => !visited.Contains(x));

        void WalkArm(Node node, string id, bool left, string nextCorner)
        {
            while (true)
            {
                visited.Add(id);
                node = left
                    ? node.Left = new Node(id, node.Position.Left())
                    : node.Right = new Node(id, node.Position.Right());

                if (Unvisited(id).Count() == 1) return; // reached the grid edge

                // the next inner-L light still has 3 free links, so the <= 2 filter skips it
                id = Unvisited(id).Single(x => x != nextCorner && Unvisited(x).Count() <= 2);
            }
        }
    }

    private static Dictionary<string, List<string>> BuildConnections(IEnumerable<string> lines)
    {
        var connections = new Dictionary<string, List<string>>();
        foreach (var line in lines)
        {
            var parts = line.Split('-');
            foreach (var to in parts[1].Split(','))
            {
                Link(parts[0], to);
                Link(to, parts[0]);
            }
        }

        return connections;

        void Link(string a, string b)
        {
            if (!connections.TryGetValue(a, out var links)) connections[a] = links = [];
            links.Add(b);
        }
    }

    private class Node(string id, Position position)
    {
        public readonly Position Position = position;
        public Node? Left, Right;

        public Node? Search(string key) => id == key ? this : Left?.Search(key) ?? Right?.Search(key);

        // first placed non-corner light that is wired to a light with these links
        public Node? SearchNeighbor(List<string> links) =>
            !Position.IsCorner && links.Contains(id)
                ? this
                : Left?.SearchNeighbor(links) ?? Right?.SearchNeighbor(links);
    }

    private readonly record struct Position(int X, int Y)
    {
        public Position Left() => new(X, Y + 1);
        public Position Right() => new(X + 1, Y);
        public bool IsCorner => X == Y;
        public bool IsLefty => Y > X;
        public static Position operator -(Position a, Position b) => new(a.X - b.X, a.Y - b.Y);
        private static long Cross(Position a, Position b) => (long)a.X * b.Y - (long)a.Y * b.X;

        public static implicit operator Position((int x, int y) value) => new(value.x, value.y);

        // affine map defined by A,B,C -> A',B',C' (handles rotation + flip), applied to point
        public static Position Transform(
            Position sourceA,
            Position sourceB,
            Position sourceC,
            Position targetA,
            Position targetB,
            Position targetC,
            Position point)
        {
            var ab = sourceB - sourceA; var ac = sourceC - sourceA; var ap = point - sourceA;

            var det = Cross(ab, ac);

            if (det == 0) throw new ArgumentException("Source points are collinear");

            var u = Cross(ap, ac); var v = Cross(ab, ap);

            var x = u * ((long)targetB.X - targetA.X) + v * ((long)targetC.X - targetA.X);
            var y = u * ((long)targetB.Y - targetA.Y) + v * ((long)targetC.Y - targetA.Y);

            if (x % det != 0 || y % det != 0) throw new InvalidOperationException("Non-integer result");

            return new Position(checked((int)(targetA.X + x / det)), checked((int)(targetA.Y + y / det)));
        }
    }
}
