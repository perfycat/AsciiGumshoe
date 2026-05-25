using SadRogue.Primitives;

namespace AsciiGumshoe;

public class Npc
{
    public string Name { get; init; } = "";
    public char Glyph { get; init; } = 'N';
    public Color Color { get; init; } = Theme.NarrativeFg;
    public string[] DialogLines { get; init; } = [];
    public Point Position { get; set; }

    // Movement
    public double MoveInterval { get; init; } = 1.5;
    public double MoveTimer { get; set; }
    public int DirectionX { get; set; } = 1;

    // Walkable row range (inclusive)
    public int MinRow { get; init; }
    public int MaxRow { get; init; }
    public int MinCol { get; init; }
    public int MaxCol { get; init; }

    private int _dialogIndex;
    private static readonly Random Rng = new();

    public string NextDialog()
    {
        if (DialogLines.Length == 0) return $"{Name} ignores you.";
        string line = DialogLines[_dialogIndex];
        _dialogIndex = (_dialogIndex + 1) % DialogLines.Length;
        return line;
    }

    public void Update(double deltaSeconds, Room room)
    {
        MoveTimer += deltaSeconds;
        if (MoveTimer < MoveInterval) return;
        MoveTimer -= MoveInterval;

        // Randomly decide: move in current direction, reverse, or stay
        int roll = Rng.Next(10);
        if (roll < 2)
        {
            // Reverse direction
            DirectionX = -DirectionX;
        }
        else if (roll < 4)
        {
            // Stay put
            return;
        }

        int newX = Position.X + DirectionX;
        int newY = Position.Y;

        // Occasionally shift rows (up/down within bounds)
        if (Rng.Next(5) == 0)
        {
            int dy = Rng.Next(2) == 0 ? -1 : 1;
            int tryY = newY + dy;
            if (tryY >= MinRow && tryY <= MaxRow)
                newY = tryY;
        }

        // Bounds and walkability check
        if (newX < MinCol || newX > MaxCol)
        {
            DirectionX = -DirectionX;
            return;
        }

        if (room.IsWalkable(newX, newY))
            Position = new Point(newX, newY);
        else
            DirectionX = -DirectionX;
    }
}
