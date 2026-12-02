using Xunit;

namespace adventOfCode._2026.Day2;

public class Day2
{
    private const string ExampleInput = "rybryb";

    private const string Waypoints = "roygbv";
    private static string DoubledWaypoints = "roygbvroygbv";
    
    [Fact]
    public void Example()
    {
        var input = ExampleInput.ToCharArray();
        
        var distances = new Dictionary<(char x, char y), int>();
        for (var i = 0; i < DoubledWaypoints.Length; i++)
        {
            var waypoint = DoubledWaypoints[i];
            for (var j = i + 1; j < DoubledWaypoints.Length; j++)
            {
                var otherWaypoint = DoubledWaypoints[j];
                distances.TryAdd((waypoint, otherWaypoint), j - i);
            }
        }

        var distance = 0;
        var currentWaypoint = Waypoints[distance];
        foreach (var t in input)
        {
            distance += distances[(currentWaypoint, t)];
            
            currentWaypoint = t;
        }
        

        Assert.Equal(16, distance);
    }
    
    [Fact]
    public void First()
    {
        var input = InputHelper.GetInput().ToCharArray();
        
        var distances = new Dictionary<(char x, char y), int>();
        for (var i = 0; i < DoubledWaypoints.Length; i++)
        {
            var waypoint = DoubledWaypoints[i];
            for (var j = i + 1; j < DoubledWaypoints.Length; j++)
            {
                var otherWaypoint = DoubledWaypoints[j];
                distances.TryAdd((waypoint, otherWaypoint), j - i);
            }
        }

        var distance = 0;
        var currentWaypoint = Waypoints[distance];
        foreach (var t in input)
        {
            distance += distances[(currentWaypoint, t)];
            
            currentWaypoint = t;
        }
        

        Assert.Equal(3270, distance);
    }
    
    [Fact]
    public void Second()
    {
        var input = InputHelper.GetInput().ToCharArray();
        
        var distances = new Dictionary<(char x, char y), int>();
        for (var i = 0; i < DoubledWaypoints.Length; i++)
        {
            var waypoint = DoubledWaypoints[i];
            for (var j = i + 1; j < DoubledWaypoints.Length; j++)
            {
                var otherWaypoint = DoubledWaypoints[j];
                distances.TryAdd((waypoint, otherWaypoint), j - i);
            }
        }

        var distancesLookup = distances.ToLookup(x => x.Key.x, x => (x.Key.y, x.Value));

        var distance = 0;
        var currentWaypoint = Waypoints[distance];
        while (input.Length > 0)
        {
            var possibleDistances = distancesLookup[currentWaypoint].ToDictionary(); 
            
            int maxDist = 0;
            int maxInput = 0;
            foreach (var possibleDistance in possibleDistances)
            {
                var fi = input.IndexOf(possibleDistance.Key);

                if (fi < 0) continue;

                (maxInput, maxDist) = possibleDistance.Value > maxDist
                    ? (fi, possibleDistance.Value)
                    : (maxInput, maxDist);
            }
            
            currentWaypoint = input[maxInput];
            input = [..input[..maxInput], ..input[(maxInput+1)..]];
            distance += maxDist;
        }

        Assert.Equal(5431, distance);
    }
}