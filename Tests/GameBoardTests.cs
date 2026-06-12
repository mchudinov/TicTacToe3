using Library;

namespace Tests;

public class GameBoardTests
{
    [Fact]
    public void NewBoard_StartsInInitialState()
    {
        var board = new GameBoard();

        Assert.Equal(GameBoard.CellCount, board.Cells.Length);
        Assert.All(board.Cells, cell => Assert.Equal(GameBoard.EmptyCell, cell));
        Assert.Equal(GameBoard.EmptyCell, board.PlayerSymbol);
        Assert.Equal(GameBoard.EmptyCell, board.ComputerSymbol);
        Assert.Equal(GameStatus.SymbolSelection, board.Status);
        Assert.False(board.IsPlayerTurn);
    }

    [Fact]
    public void Reset_RestoresInitialState()
    {
        var board = new GameBoard
        {
            PlayerSymbol = 'X',
            ComputerSymbol = 'O',
            Status = GameStatus.Active,
            IsPlayerTurn = true,
        };
        board.Cells[0] = 'X';
        board.Cells[4] = 'O';

        board.Reset();

        Assert.All(board.Cells, cell => Assert.Equal(GameBoard.EmptyCell, cell));
        Assert.Equal(GameBoard.EmptyCell, board.PlayerSymbol);
        Assert.Equal(GameBoard.EmptyCell, board.ComputerSymbol);
        Assert.Equal(GameStatus.SymbolSelection, board.Status);
        Assert.False(board.IsPlayerTurn);
    }
}
