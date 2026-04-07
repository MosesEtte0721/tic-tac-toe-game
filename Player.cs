/*
The Player class represents a player in the Tic-Tac-Toe game.
It has properties for the player's name and symbol (X or O) and a constructor to initialize these properties when a new player is created.

*/

namespace PlayerNamespace;
public class Player
{
    

    public string Name { get; }
    public string Symbol { get; }

    public Player(string name, string symbol)
    {
        Name = name;
        Symbol = symbol;
    }
    

}