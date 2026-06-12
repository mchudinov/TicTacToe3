namespace Library;

/// <summary>
/// A pure state container for a Tic-Tac-Toe game. Holds the board cells and
/// game metadata but contains no game logic (no move validation, win detection,
/// or turn rules).
/// </summary>
public sealed class GameBoard
{
    /// <summary>The number of cells on the board.</summary>
    public const int CellCount = 9;

    /// <summary>Character used to represent an empty cell.</summary>
    public const char EmptyCell = ' ';

    /// <summary>
    /// Creates a new board in the initial <see cref="GameStatus.SymbolSelection"/> state.
    /// </summary>
    public GameBoard()
    {
        Cells = new char[CellCount];
        Reset();
    }

    /// <summary>The 9 board cells, indexed 0-8.</summary>
    public char[] Cells { get; }

    /// <summary>The symbol controlled by the player.</summary>
    public char PlayerSymbol { get; set; }

    /// <summary>The symbol controlled by the computer.</summary>
    public char ComputerSymbol { get; set; }

    /// <summary>The current lifecycle state of the game.</summary>
    public GameStatus Status { get; set; }

    /// <summary>Whether it is currently the player's turn.</summary>
    public bool IsPlayerTurn { get; set; }

    /// <summary>
    /// Restores the board to its initial state: all cells empty, symbols cleared,
    /// status set to <see cref="GameStatus.SymbolSelection"/>, and player turn reset.
    /// </summary>
    public void Reset()
    {
        Array.Fill(Cells, EmptyCell);
        PlayerSymbol = EmptyCell;
        ComputerSymbol = EmptyCell;
        Status = GameStatus.SymbolSelection;
        IsPlayerTurn = false;
    }
}
