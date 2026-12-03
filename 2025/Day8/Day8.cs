using Xunit;

namespace adventOfCode._2025.Day8;

public class Day8
{
    private const string ExampleInput = """
                                        162,817,812
                                        57,618,57
                                        906,360,560
                                        592,479,940
                                        352,342,300
                                        466,668,158
                                        542,29,236
                                        431,825,988
                                        739,650,466
                                        52,470,668
                                        216,146,977
                                        819,987,18
                                        117,168,530
                                        805,96,715
                                        346,949,466
                                        970,615,88
                                        941,993,340
                                        862,61,35
                                        984,92,344
                                        425,690,689
                                        """;
    
    [Fact]
    public void First()
    {
        // var lines = ExampleInput.GetExampleInputLines();
        var lines = InputHelper.GetInputLines();

        var boxes = lines.Select((x, i) =>
        {
            var parts = x.Split(",");
            return new Box(long.Parse(parts[0]), long.Parse(parts[1]), long.Parse(parts[2]), i);
        }).ToArray();

        var pairDistances = boxes
            .OrderedPairs()
            .Select(pair => (pair.First, pair.Second, distance: pair.First.Distance(pair.Second)))
            .OrderBy(x => x.distance);

        var allCircuits = new HashSet<(Box b1, Box b2)>();
        var circuits = new DisjointSet(boxes.Length);

        foreach (var (b1, b2, _) in pairDistances)
        {
            if(!allCircuits.Add(Box.ToTuple(b1, b2))) continue;
            
            circuits.Union(b1.Index, b2.Index);
            
            if (allCircuits.Count > 999)
            {
                break;
            }
        }
        
        var sizes = new int[boxes.Length];
        for (var i = 0; i < boxes.Length; i++)
        {
            sizes[circuits.Find(i)]++;
        }
        
        var result3 = sizes
            .OrderByDescending(x => x)
            .Take(3)
            .Mul();

        Assert.Equal(50568, result3);
    }
    
    [Fact]
    public void Second()
    {
        // var lines = ExampleInput.GetExampleInputLines();
        var lines = InputHelper.GetInputLines();

        var boxes = lines.Select((x, i) =>
        {
            var parts = x.Split(",");
            return new Box(long.Parse(parts[0]), long.Parse(parts[1]), long.Parse(parts[2]), i);
        }).ToArray();

        var pairDistances = boxes
            .OrderedPairs()
            .Select(pair => (pair.First, pair.Second, distance: pair.First.Distance(pair.Second)))
            .OrderBy(x => x.distance);

        var allCircuits = new HashSet<(Box b1, Box b2)>();
        var circuits = new DisjointSet(boxes.Length);

        var groups = boxes.Length;
        foreach (var (b1, b2, _) in pairDistances)
        {
            if(!allCircuits.Add(Box.ToTuple(b1, b2))) continue;
            
            if(circuits.Union(b1.Index, b2.Index))
                groups--;

            if (groups != 1) continue;
            
            Assert.Equal(36045012, b1.X * b2.X);
            return;
        }
    }

    private readonly record struct Box(long X, long Y, long Z, int Index)
    {
        public double Distance(Box other)
        {
            var x = (X - other.X) * (X - other.X) + (Y - other.Y) * (Y - other.Y) + (Z - other.Z) * (Z - other.Z);
            return Math.Sqrt(x);
        }
         
        public static (Box Box1, Box Box2) ToTuple(Box box1, Box box2) => box1 < box2 ? (box1, box2) : (box2, box1);
        
        public static bool operator <(Box a, Box b) => a.X + a.Y + a.Z < b.X + b.Y + b.Z ;

        public static bool operator >(Box a, Box b) => a.X + a.Y + a.Z > b.X + b.Y + b.Z;
    }
}