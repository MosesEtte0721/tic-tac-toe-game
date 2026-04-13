/*
This is the main entry point of the Tic-Tac-Toe application.
It sets the console title, shows a welcome banner, initialises the game, and starts the loop.

Enhancement:
  - Console title and welcome banner added for a polished first impression.
*/
using System;

class Program
{
    static void Main()
    {
        Console.Title = "Tic-Tac-Toe";
        Console.WriteLine("================================");
        Console.WriteLine("       TIC-TAC-TOE  🎮         ");
        Console.WriteLine("================================\n");

        Game game = new Game();
        game.Play();

        Console.WriteLine("\nGame finished. Press Enter to exit.");
        Console.ReadLine();
    }
}
