using Library;

namespace Tests;

public class GameRulesTests
{
    private const char Empty = ' ';
    private const char Player = 'X';
    private const char Computer = 'O';

    /// <summary>
    /// Builds a 9-cell board, placing <paramref name="symbol"/> on the three
    /// indices of a winning line and filling the rest with empty cells.
    /// </summary>
    private static char[] BoardWithLine(int[] line, char symbol)
    {
        char[] cells = [Empty, Empty, Empty, Empty, Empty, Empty, Empty, Empty, Empty];
        foreach (int index in line)
        {
            cells[index] = symbol;
        }

        return cells;
    }

    public static IEnumerable<object[]> WinLines()
    {
        // Rows
        yield return new object[] { new[] { 0, 1, 2 } };
        yield return new object[] { new[] { 3, 4, 5 } };
        yield return new object[] { new[] { 6, 7, 8 } };
        // Columns
        yield return new object[] { new[] { 0, 3, 6 } };
        yield return new object[] { new[] { 1, 4, 7 } };
        yield return new object[] { new[] { 2, 5, 8 } };
        // Diagonals
        yield return new object[] { new[] { 0, 4, 8 } };
        yield return new object[] { new[] { 2, 4, 6 } };
    }

    [Theory]
    [MemberData(nameof(WinLines))]
    public void CheckResult_WhenPlayerCompletesAnyLine_ReturnsPlayerWins(int[] line)
    {
        char[] cells = BoardWithLine(line, Player);

        GameStatus result = GameRules.CheckResult(cells, Player, Computer);

        Assert.Equal(GameStatus.PlayerWins, result);
    }

    [Theory]
    [MemberData(nameof(WinLines))]
    public void CheckResult_WhenComputerCompletesAnyLine_ReturnsComputerWins(int[] line)
    {
        char[] cells = BoardWithLine(line, Computer);

        GameStatus result = GameRules.CheckResult(cells, Player, Computer);

        Assert.Equal(GameStatus.ComputerWins, result);
    }

    [Fact]
    public void CheckResult_WhenBoardIsFullWithNoLine_ReturnsDraw()
    {
        // X O X
        // X O O
        // O X X  -> full, no three-in-a-row.
        char[] cells =
        [
            'X', 'O', 'X',
            'X', 'O', 'O',
            'O', 'X', 'X',
        ];

        GameStatus result = GameRules.CheckResult(cells, Player, Computer);

        Assert.Equal(GameStatus.Draw, result);
    }

    [Fact]
    public void CheckResult_WhenNoWinnerAndCellsRemain_ReturnsInProgress()
    {
        // X O _
        // _ X _
        // O _ _  -> no line yet, empty cells remain.
        char[] cells =
        [
            'X', 'O', Empty,
            Empty, 'X', Empty,
            'O', Empty, Empty,
        ];

        GameStatus result = GameRules.CheckResult(cells, Player, Computer);

        Assert.Equal(GameStatus.InProgress, result);
    }

    [Fact]
    public void CheckResult_WhenEmptyBoard_ReturnsInProgress()
    {
        char[] cells = [Empty, Empty, Empty, Empty, Empty, Empty, Empty, Empty, Empty];

        GameStatus result = GameRules.CheckResult(cells, Player, Computer);

        Assert.Equal(GameStatus.InProgress, result);
    }
}
