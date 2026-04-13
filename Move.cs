/*
Move is a struct that represents a single player move in the game.
It holds the row, column, player symbol, and move number.

This satisfies the Structures requirement from the module plan.
*/
namespace MoveNamespace;

public struct Move
{
    public int    Row;
    public int    Col;
    public string Symbol;
    public int    MoveNumber;

    public Move(int row, int col, string symbol, int moveNumber)
    {
        Row        = row;
        Col        = col;
        Symbol     = symbol;
        MoveNumber = moveNumber;
    }

    public override string ToString()
    {
        return $"Move #{MoveNumber}: {Symbol} -> ({Row},{Col})";
    }
}
