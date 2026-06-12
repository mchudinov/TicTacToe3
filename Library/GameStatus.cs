namespace Library;

/// <summary>
/// Represents the lifecycle state of a Tic-Tac-Toe game.
/// </summary>
public enum GameStatus
{
    /// <summary>The player has not yet chosen their symbol.</summary>
    SymbolSelection,

    /// <summary>The game is in progress.</summary>
    Active,

    /// <summary>The player has won.</summary>
    PlayerWon,

    /// <summary>The computer has won.</summary>
    ComputerWon,

    /// <summary>The game ended without a winner.</summary>
    Draw,
}
