/*
The Game class manages the overall flow of the Tic-Tac-Toe game. 
It initializes the board, players, and file manager, 
and contains the main game loop where players take turns making moves until there is a winner or a draw. 
The game results are saved to a file for future reference.


*/

using System;
using PlayerNamespace;
using BoardNamespace;
using FileNamespace;


public class Game
    {
        private Board board;
        private Player player1;
        private Player player2;
        private FileManager fileManager;
        private string resultsFile = "game_results.txt";

        public Game()
        {
            board = new Board();
            fileManager = new FileManager();

            Console.Write("Enter name for Player 1 (X): ");
            player1 = new Player(Console.ReadLine(), "X");

            Console.Write("Enter name for Player 2 (O): ");
            player2 = new Player(Console.ReadLine(), "O");
        }

        public void Play()
        {
            Player currentPlayer = player1;

            while (true)
            {
                Console.Clear();
                fileManager.ShowPreviousResults(resultsFile);

                Console.WriteLine("\nCurrent Game Board:");
                board.ShowBoard();

                Console.WriteLine($"\n{currentPlayer.Name}'s turn ({currentPlayer.Symbol})");

                int row, col;

                Console.Write("Enter row (0-2): ");
                row = int.Parse(Console.ReadLine());

                Console.Write("Enter column (0-2): ");
                col = int.Parse(Console.ReadLine());

                if (!board.IsCellEmpty(row, col))
                {
                    Console.WriteLine("Cell is not empty! Press Enter to try again.");
                    Console.ReadLine();
                    continue;
                }

                board.SetCell(row, col, currentPlayer.Symbol);

                if (board.CheckWinner(currentPlayer.Symbol))
                {
                    Console.Clear();
                    board.ShowBoard();
                    Console.WriteLine($"{currentPlayer.Name} WINS!");

                    fileManager.SaveResult(resultsFile, $"{currentPlayer.Name} won");
                    break;
                }

                if (board.IsBoardFull())
                {
                    Console.WriteLine("It's a draw!");
                    fileManager.SaveResult(resultsFile, "Draw");
                    break;
                }

                // Switch player
                currentPlayer = (currentPlayer == player1) ? player2 : player1;
            }
        }
    }
