/*
Player hierarchy for Tic-Tac-Toe.

This satisfies the Inheritance requirement from the module plan:
  - Abstract base class  : GameParticipant  (abstract keyword)
  - Derived class 1      : Player           (human player)
  - Derived class 2      : Spectator        (read-only observer role)

Both derived classes override the abstract method GetRole() and the
virtual method Describe(), demonstrating polymorphism.
*/
namespace PlayerNamespace;

// ── Abstract base class ──────────────────────────────────────────────────────
public abstract class GameParticipant
{
    public string Name { get; }

    protected GameParticipant(string name)
    {
        Name = name;
    }

    // Every participant must declare what role they play.
    public abstract string GetRole();

    // Virtual: subclasses may override for a richer description.
    public virtual string Describe()
    {
        return $"{Name} [{GetRole()}]";
    }
}

// ── Derived class 1: human player ───────────────────────────────────────────
public class Player : GameParticipant
{
    public string Symbol { get; }
    public int    Wins   { get; set; } = 0;

    public Player(string name, string symbol) : base(name)
    {
        Symbol = symbol;
    }

    public override string GetRole() => $"Player ({Symbol})";

    public override string Describe() =>
        $"{Name} plays as '{Symbol}' | Wins: {Wins}";
}

// ── Derived class 2: spectator (observer, no symbol) ────────────────────────
public class Spectator : GameParticipant
{
    public Spectator(string name) : base(name) { }

    public override string GetRole() => "Spectator";

    public override string Describe() =>
        $"{Name} is watching the game.";
}
