namespace Library;

/// <summary>
/// Evaluates the state of a Tic-Tac-Toe board.
/// </summary>
public static class GameRules
{
    private const char Empty = ' ';

    /// <summary>
    /// The eight winning lines: three rows, three columns, and two diagonals,
    /// expressed as triples of cell indices into a row-major 3x3 board.
    /// </summary>
    private static readonly int[][] Lines =
    [
        [0, 1, 2], [3, 4, 5], [6, 7, 8], // rows
        [0, 3, 6], [1, 4, 7], [2, 5, 8], // columns
        [0, 4, 8], [2, 4, 6],            // diagonals
    ];

    /// <summary>
    /// Determines the outcome of the board for the given player and computer symbols.
    /// </summary>
    /// <param name="cells">
    /// The board as nine cells in row-major order, where an empty cell is the
    /// space character (' ').
    /// </param>
    /// <param name="playerSymbol">The symbol the player uses.</param>
    /// <param name="computerSymbol">The symbol the computer uses.</param>
    /// <returns>
    /// <see cref="GameStatus.PlayerWins"/> or <see cref="GameStatus.ComputerWins"/>
    /// when a side has a completed line; <see cref="GameStatus.Draw"/> when the
    /// board is full with no line; otherwise <see cref="GameStatus.InProgress"/>.
    /// </returns>
    public static GameStatus CheckResult(char[] cells, char playerSymbol, char computerSymbol)
    {
        foreach (int[] line in Lines)
        {
            char first = cells[line[0]];
            if (first == Empty)
            {
                continue;
            }

            if (first == cells[line[1]] && first == cells[line[2]])
            {
                if (first == playerSymbol)
                {
                    return GameStatus.PlayerWins;
                }

                if (first == computerSymbol)
                {
                    return GameStatus.ComputerWins;
                }
            }
        }

        foreach (char cell in cells)
        {
            if (cell == Empty)
            {
                return GameStatus.InProgress;
            }
        }

        return GameStatus.Draw;
    }
}
