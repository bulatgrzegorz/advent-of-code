using Xunit;

namespace adventOfCode._2021.Day4;

public class Day4
{
    [Fact]
    public void First()
    {
        var (drawnNumbers, bingoBoards) = ParseInput();

        var (wonBoard, wonNumber) = BingoGame(drawnNumbers, bingoBoards);

        Assert.Equal(49686, CalculateResult(wonBoard, wonNumber));
    }

    [Fact]
    public void Second()
    {
        var (drawnNumbers, bingoBoards) = ParseInput();

        var (wonBoard, wonNumber) = BingoLastGame(drawnNumbers, bingoBoards);

        Assert.Equal(26878, CalculateResult(wonBoard, wonNumber));
    }

    private static (List<int> drawnNumbers, List<List<(int n, int c)>> bingoBoards) ParseInput()
    {
        var inputLines = InputHelper.GetInputLines();

        var drawnNumbers = ParseDrawn(inputLines[0]);
        var bingoBoards = inputLines
            .Skip(2)
            .Where(x => !string.IsNullOrEmpty(x))
            .Chunk(5)
            .Select(x => x.SelectMany(ParseLine).Select(y => (y, 0)).ToList())
            .ToList();

        return (drawnNumbers, bingoBoards);
    }

    private static List<int> ParseDrawn(string s) => s.Split(',').Select(int.Parse).ToList();

    private static List<int> ParseLine(string s) => s.TrimStart(' ').Replace("  ", " ").Split(' ').Select(int.Parse).ToList();

    private static List<List<(int n, int c)>> CheckBoards(int number, List<List<(int n, int c)>> boards) =>
        boards.Select(x => x.Select(elem => elem is { c: 0 } && elem.n == number ? (number, 1) : elem).ToList()).ToList();

    private static readonly List<List<int>> WonIndexes =
    [
        ..Enumerable.Range(0, 5).Select(i => Enumerable.Range(i * 5, 5).ToList()),
        ..Enumerable.Range(0, 5).Select(i => Enumerable.Range(0, 5).Select(j => i + j * 5).ToList())
    ];

    private static bool Contains(List<int> xs, List<int> ys) => xs.All(ys.Contains);

    private static bool IsBoardWon(List<(int n, int c)> board) =>
        WonIndexes.Any(x => Contains(x, board.Index().Where(e => e.Item.c == 1).Select(e => e.Index).ToList()));

    private static List<(int n, int c)>? GetWonBoard(List<List<(int n, int c)>> boards) => boards.FirstOrDefault(IsBoardWon);

    private static List<(int i, List<(int n, int c)> board)> GetWonBoards(List<List<(int n, int c)>> boards) =>
        boards.Index().Where(x => IsBoardWon(x.Item)).Select(x => (x.Index, x.Item)).ToList();

    private static List<List<(int n, int c)>> FilterOutBoard(int i, List<List<(int n, int c)>> boards) =>
        boards.Where((_, ind) => ind != i).ToList();

    private static (List<(int n, int c)> board, int number) BingoGame(List<int> drawnNumbers, List<List<(int n, int c)>> boards)
    {
        var currentIndex = 0;
        while (true)
        {
            if (GetWonBoard(boards) is { } board)
            {
                return (board, drawnNumbers[currentIndex - 1]);
            }

            boards = CheckBoards(drawnNumbers[currentIndex], boards);
            currentIndex += 1;
        }
    }

    private static (List<(int n, int c)> board, int number) BingoLastGame(List<int> drawnNumbers, List<List<(int n, int c)>> boards)
    {
        var currentIndex = 0;
        while (true)
        {
            switch (GetWonBoards(boards))
            {
                case [var (_, board)] when boards.Count == 1:
                    return (board, drawnNumbers[currentIndex - 1]);
                case [var (i, _)]:
                    boards = CheckBoards(drawnNumbers[currentIndex], FilterOutBoard(i, boards));
                    currentIndex += 1;
                    break;
                case [var (i, _), ..]:
                    boards = FilterOutBoard(i, boards);
                    break;
                case []:
                    boards = CheckBoards(drawnNumbers[currentIndex], boards);
                    currentIndex += 1;
                    break;
            }
        }
    }

    private static int CalculateResult(List<(int n, int c)> wonBoard, int wonNumber)
    {
        var unmarkedSum = wonBoard.Where(x => x.c == 0).Sum(x => x.n);
        return unmarkedSum * wonNumber;
    }
}
