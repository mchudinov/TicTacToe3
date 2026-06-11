using Library;

namespace Tests;

public class GameBoardTests
{
    [Fact]
    public void NewBoard_StartsInSymbolSelectionState()
    {
        GameBoard board = new();

        AssertInitialState(board);
    }

    [Fact]
    public void NewBoard_HasNineEmptyCells()
    {
        GameBoard board = new();

        Assert.Equal(GameBoard.CellCount, board.Cells.Length);
        Assert.All(board.Cells, cell => Assert.Equal(GameBoard.Empty, cell));
    }

    [Fact]
    public void Reset_RestoresInitialState_AfterMutation()
    {
        GameBoard board = new();

        // Mutate every piece of state away from its initial value.
        board.PlayerSymbol = 'X';
        board.ComputerSymbol = 'O';
        board.Status = GameStatus.Active;
        board.IsPlayerTurn = true;
        board.Cells[0] = 'X';
        board.Cells[4] = 'O';
        board.Cells[8] = 'X';

        board.Reset();

        AssertInitialState(board);
    }

    [Fact]
    public void Reset_ClearsAllCells()
    {
        GameBoard board = new();
        Array.Fill(board.Cells, 'X');

        board.Reset();

        Assert.All(board.Cells, cell => Assert.Equal(GameBoard.Empty, cell));
    }

    [Fact]
    public void Reset_KeepsSameCellsInstance()
    {
        GameBoard board = new();
        char[] originalCells = board.Cells;

        board.Reset();

        Assert.Same(originalCells, board.Cells);
    }

    private static void AssertInitialState(GameBoard board)
    {
        Assert.Equal(GameStatus.SymbolSelection, board.Status);
        Assert.Equal(GameBoard.Empty, board.PlayerSymbol);
        Assert.Equal(GameBoard.Empty, board.ComputerSymbol);
        Assert.False(board.IsPlayerTurn);
        Assert.Equal(GameBoard.CellCount, board.Cells.Length);
        Assert.All(board.Cells, cell => Assert.Equal(GameBoard.Empty, cell));
    }
}
