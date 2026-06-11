namespace Library;

/// <summary>
/// The outcome of evaluating a Tic-Tac-Toe board.
/// </summary>
public enum GameStatus
{
    /// <summary>
    /// The game is still in progress: no winner and at least one empty cell.
    /// </summary>
    InProgress,

    /// <summary>
    /// The player (the side using <c>playerSymbol</c>) has a winning line.
    /// </summary>
    PlayerWins,

    /// <summary>
    /// The computer (the side using <c>computerSymbol</c>) has a winning line.
    /// </summary>
    ComputerWins,

    /// <summary>
    /// The board is full with no winning line.
    /// </summary>
    Draw,
}
