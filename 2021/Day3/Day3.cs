using Xunit;

namespace adventOfCode._2021.Day3;

public class Day3
{
    private enum CommonType { Less, Most }

    [Fact]
    public void First()
    {
        var inputBinaries = ParseInput();

        var partOneResult = GetCommons(CommonType.Most, 1, inputBinaries);
        var multiplied = BinaryToInt(partOneResult) * BinaryToInt(partOneResult.Select(y => y == 1 ? 0 : 1));

        Assert.Equal(1131506, multiplied);
    }

    [Fact]
    public void Second()
    {
        var inputBinaries = ParseInput();

        var oxygen = BinaryToInt(Suited(CommonType.Most, 1, inputBinaries));
        var c02 = BinaryToInt(Suited(CommonType.Less, 0, inputBinaries));

        Assert.Equal(7863147, oxygen * c02);
    }

    private static List<int[]> ParseInput() =>
        InputHelper.ReadInputLines().Select(x => x.Select(c => c - '0').ToArray()).ToList();

    private static int Compare(CommonType commonType, int x, double y, int equalDef) => commonType switch
    {
        CommonType.Most => x == y ? equalDef : x > y ? 1 : 0,
        CommonType.Less => x == y ? equalDef : x > y ? 0 : 1,
        _ => throw new ArgumentOutOfRangeException(nameof(commonType))
    };

    private static int BinaryToInt(IEnumerable<int> s) => Convert.ToInt32(string.Concat(s), 2);

    private static int[] GetCommons(CommonType commonType, int d, List<int[]> input) =>
        input
            .Aggregate(new int[12], (acc, x) => x.Select((y, i) => acc[i] + y).ToArray())
            .Select(x => Compare(commonType, x, input.Count / 2.0, d))
            .ToArray();

    private static List<int[]> Filter(CommonType commonType, int equalDef, List<int[]> input, int index)
    {
        var mostCommonOnIndex = GetCommons(commonType, equalDef, input)[index];
        return input.Where(x => x[index] == mostCommonOnIndex).ToList();
    }

    private static int[] Suited(CommonType commonType, int equalDef, List<int[]> input)
    {
        var currentIndex = 0;
        while (true)
        {
            switch (input.Count)
            {
                case 0: throw new Exception();
                case 1: return input[0];
                default:
                    input = Filter(commonType, equalDef, input, currentIndex);
                    currentIndex += 1;
                    break;
            }
        }
    }
}
