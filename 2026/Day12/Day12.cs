using Xunit;

namespace adventOfCode._2026.Day12;

public class Day12
{
    private const string ExampleInput = """
                                        Room "T":
                                        
                                        92tt9
                                        2929t
                                        TTt2T
                                        ttt29
                                        99t9t
                                        
                                        ##.##
                                        ##..#
                                        ..#..
                                        #...#
                                        ##.##
                                        
                                        
                                        Room "t":
                                        
                                        t9tt9
                                        9t2tt
                                        t9t9t
                                        tt22t
                                        9tt29
                                        
                                        ##.##
                                        ##..#
                                        ..#..
                                        #..##
                                        ##.##
                                        
                                        
                                        Room "9":
                                        
                                        92229
                                        ttt9t
                                        t2ttt
                                        t9t29
                                        9tt9t
                                        
                                        ##.##
                                        ###.#
                                        ..#..
                                        #.###
                                        ##.##
                                        
                                        
                                        Room "2":
                                        
                                        92299
                                        222t2
                                        222t2
                                        9t222
                                        29229
                                        
                                        ##.##
                                        #..##
                                        ..#..
                                        ##..#
                                        ##.##
                                        """;

    private const char StartRoom = 'T';

    [Fact]
    public void Example()
    {
        var rooms = Parse(ExampleInput.GetExampleInputLines());

        Assert.Equal(40, FewestSteps(rooms, StartRoom, 1));
    }

    [Fact]
    public void Example2()
    {
        var rooms = Parse(ExampleInput.GetExampleInputLines());

        Assert.Equal(19472200, FewestSteps(rooms, StartRoom, 9));
    }

    [Fact]
    public void First()
    {
        var rooms = Parse(InputHelper.GetInputLines());

        Assert.Equal(1286, FewestSteps(rooms, StartRoom, 1));
    }

    [Fact]
    public void Second()
    {
        var rooms = Parse(InputHelper.GetInputLines());

        Assert.Equal(999931864271214, FewestSteps(rooms, StartRoom, 9));
    }

    private static Dictionary<char, Room> Parse(string[] lines)
    {
        var rooms = new Dictionary<char, Room>();
        foreach (var (index, line) in lines.Index().Where(x => x.Item.StartsWith("Room")))
        {
            var id = line[line.IndexOf('"') + 1];
            var recursive = lines[(index + 2)..].TakeWhile(x => !string.IsNullOrWhiteSpace(x)).ToGrid();
            var mundane = lines[(index + recursive.Length + 3)..].TakeWhile(x => !string.IsNullOrWhiteSpace(x)).ToGrid();

            rooms[id] = new Room(id, recursive, mundane);
        }

        return rooms;
    }

    // fewest steps from the left edge to the right edge of room `id` expanded to `depth`
    private static long FewestSteps(Dictionary<char, Room> rooms, char id, int depth)
    {
        var last = rooms[id].Size(depth) - 1;

        return Exits(id, depth, rooms, [])
            .Where(e => e.start.Col == 0 && e.end.Col == last || e.end.Col == 0 && e.start.Col == last)
            .Min(e => e.distance);
    }

    // M(d): every pair of open cells on the outer edge of room `id` expanded to `depth`, with the fewest steps between them.
    // d = 0 is the mundane grid; d > 0 stitches the M(d-1) of every cell of the recursive grid together.
    private static (LongCoordinate start, LongCoordinate end, long distance)[] Exits(char id, int depth,
        Dictionary<char, Room> rooms, Dictionary<(char, int), (LongCoordinate start, LongCoordinate end, long distance)[]> cache)
    {
        if (cache.TryGetValue((id, depth), out var cached)) return cached;
        if (depth == 0) return cache[(id, 0)] = [.. rooms[id].Exits];

        var room = rooms[id];
        var sub = room.Size(depth - 1);
        var links = new List<(LongCoordinate from, LongCoordinate to, long distance)>();
        foreach (var cell in room.Recursive.EnumerateAll())
        {
            var offset = new LongCoordinate(cell.Row * sub, cell.Col * sub);
            foreach (var (start, end, distance) in Exits(room.Recursive.At(cell), depth - 1, rooms, cache))
            {
                links.Add((start + offset, end + offset, distance));
                links.Add((end + offset, start + offset, distance));
            }
        }

        // Overall coordinates make the edge alignment trivial: facing openings of neighbouring cells sit one step apart.
        var nodes = links.Select(l => l.from).ToHashSet();
        foreach (var node in nodes)
        {
            foreach (var direction in Direction.All)
            {
                if (nodes.Contains(node.Move(direction))) links.Add((node, node.Move(direction), 1));
            }
        }

        var size = room.Size(depth);
        var outer = nodes.Where(n => n.Row == 0 || n.Col == 0 || n.Row == size - 1 || n.Col == size - 1).ToArray();
        var neighbours = links.ToLookup(l => l.from, l => (l.to, l.distance));

        // shortcut: one Dijkstra per exit pair, cheap while few outer openings connect (example: one pair per depth); go single-source per exit if the real input has many
        return cache[(id, depth)] =
        [
            .. from start in outer
            from end in outer
            where start < end
            let distance = Graph.Dijkstra(start, n => n == end, n => neighbours[n])
            where distance > 0 // Dijkstra returns 0 when unreachable
            select (start, end, distance)
        ];
    }

    // Overall coordinate in an expanded room: the real input reaches 19^10 per side, past int.
    private readonly record struct LongCoordinate(long Row, long Col)
    {
        public LongCoordinate Move(Direction direction) => this + new Coordinate(0, 0).Move(direction);

        public static implicit operator LongCoordinate(Coordinate c) => new(c.Row, c.Col);
        public static LongCoordinate operator +(LongCoordinate a, LongCoordinate b) => new(a.Row + b.Row, a.Col + b.Col);
        public static bool operator <(LongCoordinate a, LongCoordinate b) => a.Row < b.Row || a.Row == b.Row && a.Col < b.Col;
        public static bool operator >(LongCoordinate a, LongCoordinate b) => b < a;
    }
   
    private record struct Room(char Id, char[][] Recursive, char[][] Mundane)
    {
        public (LongCoordinate start, LongCoordinate end, long distance)[] Exits => field ??= [.. GetExits()];
        
        // Side length of this room expanded to `depth`; rooms are square and all the same size.
        public long Size(int depth) => Mundane.Rows * (long)Math.Pow(Recursive.Rows, depth);
        private IEnumerable<(LongCoordinate start, LongCoordinate end, long distance)> GetExits()
        {
            var m = Mundane;
            var allExits = Mundane.FindAll((x, c) => x is '.' && m.IsEdge(c)).ToList();

            foreach (var (start, end) in allExits.SelectMany(x => allExits, (x, y) => (x, y))
                         .Where(tuple => tuple.x < tuple.y))
            {
                var dist = Graph.BreadthFirstSearch(start,
                    x => x == end,
                    x => m.GetNeighbours(x, (_, v) => v is '.').Select(n => n.neighbor));
                if(dist < 0) continue;
                
                yield return (start, end, dist);
            }
        }
    }
}
