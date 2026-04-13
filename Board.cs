namespace BoardNamespace;
/*
This class represents the game board for Tic-Tac-Toe.
It provides methods to display the board, check if a cell is empty, set a cell with a player's symbol,
check for a winner, check if the board is full, and get a text snapshot for file logging.


  - ShowBoard() renders X in cyan and O in yellow for easy visual distinction.
  - GetBoardSnapshot() returns a plain-text string of the board for writing to the game log.
  - Reset() clears the board so the same instance can be reused for a rematch.
*/
public class Board
{
    private string[,] grid = new string[3, 3];

    public Board()
    {
        Reset();
    }

    // Enhancement: Reset allows replaying without creating a new Board object.
    public void Reset()
    {
        for (int row = 0; row < 3; row++)
            for (int col = 0; col < 3; col++)
                grid[row, col] = " ";
    }

    //  X prints in cyan, O in yellow so players can instantly tell them apart.
    public void ShowBoard()
    {
        Console.WriteLine("     0   1   2");
        Console.WriteLine("   +-----------+");
        for (int row = 0; row < 3; row++)
        {
            Console.Write($" {row} |");
            for (int col = 0; col < 3; col++)
            {
                string cell = grid[row, col];
                Console.Write(" ");
                if (cell == "X")
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write("X");
                    Console.ResetColor();
                }
                else if (cell == "O")
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("O");
                    Console.ResetColor();
                }
                else
                {
                    Console.Write(" ");
                }
                Console.Write(col < 2 ? " |" : " |");
            }
            Console.WriteLine();
            if (row < 2) Console.WriteLine("   +-----------+");
        }
        Console.WriteLine("   +-----------+");
    }

    // Enhancement: plain-text snapshot used by FileManager to write the final board to the log.
    public string GetBoardSnapshot()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("    0   1   2");
        sb.AppendLine("  +---+---+---+");
        for (int row = 0; row < 3; row++)
        {
            sb.AppendLine($"{row} | {grid[row, 0]} | {grid[row, 1]} | {grid[row, 2]} |");
            sb.AppendLine("  +---+---+---+");
        }
        return sb.ToString();
    }

    public bool IsCellEmpty(int row, int col)
    {
        return grid[row, col] == " ";
    }

    public void SetCell(int row, int col, string symbol)
    {
        grid[row, col] = symbol;
    }

    public bool CheckWinner(string symbol)
    {
        // Rows
        for (int row = 0; row < 3; row++)
            if (grid[row, 0] == symbol && grid[row, 1] == symbol && grid[row, 2] == symbol)
                return true;

        // Columns
        for (int col = 0; col < 3; col++)
            if (grid[0, col] == symbol && grid[1, col] == symbol && grid[2, col] == symbol)
                return true;

        // Diagonals
        if (grid[0, 0] == symbol && grid[1, 1] == symbol && grid[2, 2] == symbol)
            return true;

        if (grid[0, 2] == symbol && grid[1, 1] == symbol && grid[2, 0] == symbol)
            return true;

        return false;
    }

    public bool IsBoardFull()
    {
        for (int row = 0; row < 3; row++)
            for (int col = 0; col < 3; col++)
                if (grid[row, col] == " ") return false;
        return true;
    }
}
