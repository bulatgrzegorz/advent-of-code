using System.Text.RegularExpressions;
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

    [Fact]
    public void Example()
    {
        var lines = InputHelper.GetInputLines();
        // var lines = ExampleInput.GetExampleInputLines();

        var rooms = new List<Room>();
        foreach (var v in lines.Index().Where(x => x.Item.StartsWith("Room")))
        {

            var roomId = v.Item[v.Item.IndexOf('"') + 1];
            // i++;
            var recursive = lines[(v.Index+2)..].TakeWhile(x => !string.IsNullOrWhiteSpace(x)).ToGrid();
            var mundane = lines[(v.Index+recursive.Length+3)..].TakeWhile(x => !string.IsNullOrWhiteSpace(x)).ToGrid();
            
            rooms.Add(new Room(roomId, recursive, mundane));
        }

        var depth = 1;
        var roomsDict = rooms.ToDictionary(x => x.Id, x => x);
        var start = roomsDict['T'];

        // Assert.Equal(40, FewestSteps(roomsDict, start.Id, depth));
        // Assert.Equal(19472200, FewestSteps(roomsDict, start.Id, 9)); // 8 recursive expansions
        // Assert.Equal(999931864271214, FewestSteps(roomsDict, start.Id, 9)); // real input, 8 recursive expansions

        // var aaaa = start.GetLeftExits(1, roomsDict).ToList();
        // foreach (var (c, v) in start.Recursive.LeftEdge())
        // {
        //     // foreach (var (mc, mv) in roomsDict[v].Mundane.LeftEdge())
        //     // {
        //     //     Graph.BreadthFirstSearch(mc, c => )
        //     // }
        // }
        // foreach (var v in rooms)
        // {
        //     var exits = v.Exits;
        //     
        // }

        // foreach (var x in a)
        // {
        //     roomsDict[x].Exits
        // }

        //we look for some empty space at 0 column
        //looking for neighbors - 
        //we might be inside the graph, so that's simply check of surrounding cells
        //we might also be at the edge (remember x, y)
        //then we might go 'up' in depth (no up? no neighbor)
        //get neighbors of current 'cell'
        //get 'down' in depth to new cell
        //locate yourself on it (match remembered x, y)
        //return

        //ultimately, we want to go from left to right
        //issue is, sometimes we will need to go to top edge of one cell to travel right on over there

        //For sure, it will be not possible to calculate route with brute-force - to large
        //we need to pre-calculate -
        //we have all mundane - we can calculate all routes from edge to edge
        //for example
        // ##.##         ##.##  ##.##  ##x##
        // ##..#         ##..#  ##..#  ##xx#
        // ..#..    =>   xx#..  xx#xx  xx#x.
        // #...#         #xx.#  #xxx#  #xxx#
        // ##.##         ##x##, ##.##, ##.##
        // ^map          ^down  ^right ^top

        //how that will help? We need to calculate path, we know we are in given mundane
        //we already know what starts&exits we have (start, exit, length)[]
        //then we can cache it on higher 'depth'
        //so at start - calculate all those starts&exits
        //then connecting more mudane is easy, we're just connecting start with exit with start with exit
        //but that lowest depth 

//  t 9 
//  9 t
//
//  ##.##  ##.##           ##.##  ##.##
//  ##..#  ###.#           ##..#  ###.#
//  ..#..  ..#..           ..#..  ..#..
//  #..##  #.###           #..##  #.###
//  ##.##  ##.##           ##.##  ##.##
//                   =>                
//  ##.##  ##.##           ##.##  ##.##
//  ###.#  ##..#           ###.#  ##..#
//  ..#..  ..#..           ..#..  ..#..
//  #.###  #..##           #.###  #..##
//  ##.##  ##.##           ##.##  ##.##




    }

    private static long FewestSteps(Dictionary<char, Room> rooms, char id, int depth)
    {
        var last = rooms[id].Size(depth) - 1;
        var exits = Exits(id, depth, rooms, []);
        var ew = exits.Where(e =>
                e.start.Col == 0 && e.end.Col == last || e.end.Col == 0 && e.start.Col == last);
            var ewm = ew.Min(e => e.distance);
            return ewm;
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
