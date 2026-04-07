namespace BoardNamespace;
/*
This class represents the game board for Tic-Tac-Toe.
It provides methods to display the board, check if a cell is empty, set a cell with a player's symbol, 
check for a winner, and check if the board is full.


*/
public class Board
{
    private string[,] grid = new string[3, 3];
    public Board()
    {
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                grid[row, col] = " ";
            }
        }
    }

    public void ShowBoard()
    {
        Console.WriteLine("  0 |  1 |  2");
        for (int row = 0; row < 3; row++)
        {
            Console.Write($"{row} ");
            for (int col = 0; col < 3; col++)
            {
                Console.Write($" {grid[row, col]} ");
                Console.WriteLine($"{row} {grid[row, 0]} | {grid[row, 1]} | {grid[row, 2]}");
                
                if (col < 2) 
                {
                    Console.Write("|");
                }
            }                                                                                                                                                                                                                                                                                                                                                                 
            Console.WriteLine();
            if (row < 2) {Console.WriteLine("  ---+---+---");}
        }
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
        {
            if (grid[row, 0] == symbol && grid[row, 1] == symbol && grid[row, 2] == symbol)
                return true;
        }

        // Columns
        for (int col = 0; col < 3; col++)
        {
            if (grid[0, col] == symbol && grid[1, col] == symbol && grid[2, col] == symbol)
                return true;
        }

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