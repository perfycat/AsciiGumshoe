using SadConsole.Input;
using SadRogue.Primitives;

namespace AsciiGumshoe;

public record struct RoomExit(string TargetRoomId, Point SpawnPosition, string? Message = null);

public record Interaction(string Description, RoomExit? Exit = null, string? ScoreId = null, int ScoreValue = 0);

public record ClickRegion(int X1, int Y1, int X2, int Y2, Interaction Action)
{
    public bool Contains(Point p) => p.X >= X1 && p.X <= X2 && p.Y >= Y1 && p.Y <= Y2;
}

public class Room
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required string[] Map { get; init; }
    public required Point PlayerStart { get; init; }
    public Dictionary<Point, RoomExit> Exits { get; init; } = [];
    public Dictionary<Point, Interaction> Interactions { get; init; } = [];
    public Dictionary<Point, Interaction> ClickTargets { get; init; } = [];
    public List<ClickRegion> ClickRegions { get; init; } = [];
    public Dictionary<Keys, Interaction> KeyBindings { get; init; } = [];
    public List<Npc> Npcs { get; init; } = [];
    public List<Car> Cars { get; } = [];
    public int[] RoadRows { get; init; } = [];
    public bool IsFirstPerson { get; init; }

    public int Width => Map.Length > 0 ? Map[0].Length : 0;
    public int Height => Map.Length;

    private static readonly HashSet<char> BlockingChars =
    [
        '═', '║', '╔', '╗', '╚', '╝', '╠', '╣', '╦', '╩', '╬',
        '╡', '╞', '╤', '╧',
        '┌', '┐', '└', '┘', '─', '│',
        '▒', '░', '▓', '█',
        '♠', '☼', '♦', '◘', '♫', '△', '▽', '○', '●',
        '~', '*', '¤',
        ' '
    ];

    public bool IsWalkable(int x, int y)
    {
        if (x < 0 || y < 0 || y >= Height || x >= Width) return false;
        if (Exits.ContainsKey(new Point(x, y))) return true;
        return !BlockingChars.Contains(Map[y][x]);
    }

    public char GetTile(int x, int y)
    {
        if (y < 0 || y >= Height || x < 0 || x >= Width) return ' ';
        return Map[y][x];
    }

    public Interaction? FindNearbyInteraction(Point playerPos)
    {
        Interaction? best = null;
        int bestDist = int.MaxValue;

        foreach (var (pos, interaction) in Interactions)
        {
            int dist = Math.Abs(pos.X - playerPos.X) + Math.Abs(pos.Y - playerPos.Y);
            if (dist <= 2 && dist < bestDist)
            {
                best = interaction;
                bestDist = dist;
            }
        }

        return best;
    }

    public RoomExit? GetExit(Point pos)
    {
        return Exits.TryGetValue(pos, out var exit) ? exit : null;
    }
}
