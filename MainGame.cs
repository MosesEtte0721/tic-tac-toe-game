/*
The Game class manages the overall flow of the Tic-Tac-Toe game.
It initializes the board, players, and file manager, and runs the main game loop.

Requirements satisfied here:
  - Variables    : board, player fields, resultsFile, moveCount, moveHistory
  - Expressions  : boolean checks, ternary player switch, string interpolation
  - Conditionals : if/else for win, draw, invalid input, play-again
  - Loops        : while game loop, play-again loop
  - Functions    : Play(), PlayRound(), GetValidInput()
  - Classes      : Game class (Board, Player, FileManager used as fields)
  - Struct usage : Move struct records every move; list passed to SaveResult
  - File I/O     : SaveResult writes result + move history + board to file
  - Inheritance  : Player derives from abstract GameParticipant (see Player.cs)
*/

using System;
using System.Collections.Generic;
using PlayerNamespace;
using BoardNamespace;
using FileNamespace;
using MoveNamespace;

public class Game
{
    private Board       board;
    private Player      player1;
    private Player      player2;
    private FileManager fileManager;
    private string      resultsFile = "game_results.txt";

    public Game()
    {
        board       = new Board();
        fileManager = new FileManager();

        Console.Write("Enter name for Player 1 (X): ");
        player1 = new Player(Console.ReadLine() ?? "Player 1", "X");

        Console.Write("Enter name for Player 2 (O): ");
        player2 = new Player(Console.ReadLine() ?? "Player 2", "O");
    }

    // Outer play-again loop — keeps session alive across rematches.
    public void Play()
    {
        while (true)
        {
            board.Reset();
            PlayRound();

            Console.WriteLine($"\n--- Score: {player1.Name} {player1.Wins} | {player2.Name} {player2.Wins} ---");
            Console.Write("\nPlay again? (y/n): ");
            string again = Console.ReadLine()?.Trim().ToLower() ?? "n";
            if (again != "y") break;
        }

        Console.WriteLine("\nThanks for playing! Final scores:");
        Console.WriteLine($"  {player1.Describe()}");
        Console.WriteLine($"  {player2.Describe()}");
    }

    private void PlayRound()
    {
        Player currentPlayer = player1;
        int    moveCount     = 0;

        // Move struct list — records every move this round for the file log.
        List<Move> moveHistory = new List<Move>();

        while (true)
        {
            Console.Clear();
            fileManager.ShowPreviousResults(resultsFile);

            Console.WriteLine($"\nScore -> {player1.Describe()}  |  {player2.Describe()}   [Move #{moveCount + 1}]");
            Console.WriteLine("\nCurrent Game Board:");
            board.ShowBoard();
            Console.WriteLine($"\n{currentPlayer.Name}'s turn ({currentPlayer.Symbol})");

            int row = GetValidInput("Enter row (0-2): ");
            int col = GetValidInput("Enter column (0-2): ");

            if (!board.IsCellEmpty(row, col))
            {
                Console.WriteLine("That cell is already taken! Press Enter to try again.");
                Console.ReadLine();
                continue;
            }

            board.SetCell(row, col, currentPlayer.Symbol);
            moveCount++;

            // Record this move using the Move struct.
            moveHistory.Add(new Move(row, col, currentPlayer.Symbol, moveCount));

            if (board.CheckWinner(currentPlayer.Symbol))
            {
                Console.Clear();
                board.ShowBoard();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n🎉  {currentPlayer.Name} WINS!  🎉");
                Console.ResetColor();

                currentPlayer.Wins++;
                fileManager.SaveResult(resultsFile,
                    $"{currentPlayer.Name} won",
                    board.GetBoardSnapshot(),
                    moveHistory);
                Console.ReadLine();
                return;
            }

            if (board.IsBoardFull())
            {
                Console.Clear();
                board.ShowBoard();
                Console.WriteLine("\nIt's a draw!");
                fileManager.SaveResult(resultsFile, "Draw", board.GetBoardSnapshot(), moveHistory);
                Console.ReadLine();
                return;
            }

            currentPlayer = (currentPlayer == player1) ? player2 : player1;
        }
    }

    // Input validation helper — loops until a valid 0-2 integer is entered.
    private int GetValidInput(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string raw = Console.ReadLine() ?? "";
            if (int.TryParse(raw, out int value) && value >= 0 && value <= 2)
                return value;
            Console.WriteLine("  Invalid input — please enter 0, 1, or 2.");
        }
    }
}
