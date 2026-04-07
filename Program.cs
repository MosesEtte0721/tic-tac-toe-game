/*
"""
This is the main entry point of the Tic-Tac-Toe application. 
It initializes the game and starts the game loop.

"""
*/
using System;
using System.IO;
using Greetings;
using ReadWriteFiles;

// string text = "Hello World!";
// string pathWrite = "write.txt";
// string pathAppend = "append.txt";

// HelloWorld.SayHello(text);
// ReadWrite.WriteToFile(pathWrite, text);

// string pathRead = "write.txt";
// ReadWrite.ReadFromFile(pathRead);
// ReadWrite.AppendToFile(pathAppend, "\nThis is an appended line.");

class Program
{
    static void Main()
    {
        Game game = new Game();
        game.Play();

        Console.WriteLine("\nGame finished. Press Enter to exit.");
        Console.ReadLine();
    }
}

// Game game = new Game();
// game.Play();

// Console.WriteLine("\nGame finished. Press Enter to exit.");
// Console.ReadLine();






