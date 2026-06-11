namespace Library;

/// <summary>
/// The lifecycle states of a Tic-Tac-Toe game.
/// </summary>
public enum GameStatus
{
    /// <summary>The player has not yet chosen a symbol; the game has not started.</summary>
    SymbolSelection,

    /// <summary>The game is in progress and awaiting moves.</summary>
    Active,

    /// <summary>The player has won.</summary>
    PlayerWon,

    /// <summary>The computer has won.</summary>
    ComputerWon,

    /// <summary>The game ended with no winner.</summary>
    Draw,
}

/// <summary>
/// Holds the state of a single Tic-Tac-Toe game. This type carries no game
/// logic: it neither validates moves nor detects wins. It only stores state
/// and resets that state to its initial values.
/// </summary>
public sealed class GameBoard
{
    /// <summary>The value of a cell that has not been played.</summary>
    public const char Empty = ' ';

    /// <summary>The number of cells on the board.</summary>
    public const int CellCount = 9;

    /// <summary>
    /// Creates a board in its initial <see cref="GameStatus.SymbolSelection"/> state.
    /// </summary>
    public GameBoard() => Reset();

    /// <summary>
    /// The nine board cells in row-major order. An unplayed cell holds
    /// <see cref="Empty"/>.
    /// </summary>
    public char[] Cells { get; } = new char[CellCount];

    /// <summary>The symbol the player marks cells with. <see cref="Empty"/> until chosen.</summary>
    public char PlayerSymbol { get; set; }

    /// <summary>The symbol the computer marks cells with. <see cref="Empty"/> until chosen.</summary>
    public char ComputerSymbol { get; set; }

    /// <summary>The current lifecycle state of the game.</summary>
    public GameStatus Status { get; set; }

    /// <summary>Whether it is currently the player's turn to move.</summary>
    public bool IsPlayerTurn { get; set; }

    /// <summary>
    /// Restores the board to its initial state: every cell empty, no symbols
    /// chosen, <see cref="GameStatus.SymbolSelection"/>, and not the player's turn.
    /// </summary>
    public void Reset()
    {
        Array.Fill(Cells, Empty);
        PlayerSymbol = Empty;
        ComputerSymbol = Empty;
        Status = GameStatus.SymbolSelection;
        IsPlayerTurn = false;
    }
}
