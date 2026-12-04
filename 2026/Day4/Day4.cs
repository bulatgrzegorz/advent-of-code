using Xunit;

namespace adventOfCode._2026.Day4;

public class Day4
{
    private const string ExampleInput = """
                                        rgbrgbrgbr
                                        ?rv
                                        o??v???y
                                        ??bg?v??
                                        ??b?????
                                        ???
                                        """;

    private const string ExampleTwo = "rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r";
    
    [Fact]
    public void Example()
    {
        var inputLines = ExampleInput.GetExampleInputLines();

        var sum = 0;
        foreach (var line in inputLines.Select(x => x.ToCharArray()))
        {
            var currentLength = 0;
            looking: while (currentLength < line.Length)
            {
                currentLength++;
                var currentProb = line[..currentLength];

                foreach (var lineChunk in line.Chunk(currentLength).Skip(1))
                {
                    for (var i = 0; i < currentLength && i < lineChunk.Length; i++)
                    {
                        if(currentProb[i] == lineChunk[i]) continue;
                        if (lineChunk[i] == '?') continue;
                        if (currentProb[i] == '?')
                        {
                            currentProb[i] = lineChunk[i];
                            continue;
                        }
                        
                        continue looking;
                    }
                }

                sum += currentLength;
                break;
            }
        }
        
        Assert.Equal(16, sum);
    }

    [Fact]
    public void Example2()
    {
        var inputLine = ExampleTwo.ToCharArray();
        
        var currentLength = 0;
        looking: while (currentLength < inputLine.Length)
        {
            currentLength++;
            var currentProb = inputLine[..currentLength];

            foreach (var lineChunk in inputLine.Chunk(currentLength).Skip(1))
            {
                for (var i = 0; i < currentLength && i < lineChunk.Length; i++)
                {
                    if (currentProb[i] == lineChunk[i]) continue;
                    if (lineChunk[i] == '?') continue;
                    if (currentProb[i] == '?')
                    {
                        currentProb[i] = lineChunk[i];
                        continue;
                    }

                    continue looking;
                }
            }
            
            break;
        }
        
        Assert.Equal(16, currentLength);
    }

    [Fact]
    public void First()
    {
        var inputLines = InputHelper.GetInputLines();

        var sum = 0;
        foreach (var line in inputLines.Select(x => x.ToCharArray()))
        {
            var currentLength = 0;
            looking: while (currentLength < line.Length)
            {
                currentLength++;
                var currentProb = line[..currentLength];

                foreach (var lineChunk in line.Chunk(currentLength).Skip(1))
                {
                    for (var i = 0; i < currentLength && i < lineChunk.Length; i++)
                    {
                        if(currentProb[i] == lineChunk[i]) continue;
                        if (lineChunk[i] == '?') continue;
                        if (currentProb[i] == '?')
                        {
                            currentProb[i] = lineChunk[i];
                            continue;
                        }
                        
                        continue looking;
                    }
                }

                sum += currentLength;
                break;
            }
        }
        
        Assert.Equal(8023, sum);
    }
    
    [Fact]
    public void Second()
    {
        var inputLine = string.Join(string.Empty, InputHelper.GetInputLines()).ToCharArray();
        
        var currentLength = 0;
        looking: while (currentLength < inputLine.Length)
        {
            currentLength++;
            var currentProb = inputLine[..currentLength];

            foreach (var lineChunk in inputLine.Chunk(currentLength).Skip(1))
            {
                for (var i = 0; i < currentLength && i < lineChunk.Length; i++)
                {
                    if (currentProb[i] == lineChunk[i]) continue;
                    if (lineChunk[i] == '?') continue;
                    if (currentProb[i] == '?')
                    {
                        currentProb[i] = lineChunk[i];
                        continue;
                    }

                    continue looking;
                }
            }
            
            break;
        }
        
        Assert.Equal(1524, currentLength);
    }
    
}