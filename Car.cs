using SadRogue.Primitives;

namespace AsciiGumshoe;

public class Car
{
    // Car body glyphs: direction-dependent
    // Rightward:  [==>
    // Leftward:   <==]
    public int Row { get; set; }
    public int HeadX { get; set; }
    public int Direction { get; set; } // +1 = right, -1 = left
    public Color BodyColor { get; init; }
    public double Speed { get; init; } = 0.15; // seconds per tile
    public double MoveTimer { get; set; }
    public bool Honking { get; set; }
    public double HonkTimer { get; set; }
    public bool Active { get; set; }

    public const int Length = 4;

    private static readonly Random Rng = new();

    // All positions occupied by this car
    public IEnumerable<(int X, char Glyph)> GetTiles()
    {
        if (Direction > 0)
        {
            // Rightward: [==>   head is rightmost
            yield return (HeadX, '>');
            yield return (HeadX - 1, '=');
            yield return (HeadX - 2, '=');
            yield return (HeadX - 3, '[');
        }
        else
        {
            // Leftward: <==]   head is leftmost
            yield return (HeadX, '<');
            yield return (HeadX + 1, '=');
            yield return (HeadX + 2, '=');
            yield return (HeadX + 3, ']');
        }
    }

    public int TailX => Direction > 0 ? HeadX - (Length - 1) : HeadX + (Length - 1);

    public bool OccupiesColumn(int col)
    {
        if (Direction > 0)
            return col >= HeadX - (Length - 1) && col <= HeadX;
        else
            return col >= HeadX && col <= HeadX + (Length - 1);
    }

    public bool IsPlayerBlocking(Point playerPos)
    {
        if (playerPos.Y != Row) return false;

        // Check if player is in the next tile ahead
        int nextX = HeadX + Direction;
        return playerPos.X == nextX;
    }

    public bool IsCarAhead(Car other)
    {
        if (!other.Active || other.Row != Row || other.Direction != Direction) return false;

        if (Direction > 0)
        {
            // Both going right: is other's tail just ahead of our head?
            return other.TailX > HeadX && other.TailX <= HeadX + 2;
        }
        else
        {
            // Both going left: is other's tail just ahead of our head?
            return other.TailX < HeadX && other.TailX >= HeadX - 2;
        }
    }

    public void Update(double deltaSeconds, Point playerPos, int mapWidth, List<Car> allCars)
    {
        if (!Active) return;

        // Handle honk display timer
        if (Honking)
        {
            HonkTimer += deltaSeconds;
            if (HonkTimer > 1.5)
            {
                Honking = false;
                HonkTimer = 0;
            }
        }

        MoveTimer += deltaSeconds;
        if (MoveTimer < Speed) return;
        MoveTimer -= Speed;

        // Check if player is blocking
        if (IsPlayerBlocking(playerPos))
        {
            if (!Honking)
            {
                Honking = true;
                HonkTimer = 0;
            }
            return;
        }

        // Check if another car is directly ahead
        foreach (var other in allCars)
        {
            if (other != this && IsCarAhead(other))
                return; // Wait behind the car ahead
        }

        Honking = false;
        HonkTimer = 0;

        HeadX += Direction;

        // Check if fully off-screen
        if (Direction > 0 && HeadX - Length >= mapWidth)
            Active = false;
        else if (Direction < 0 && HeadX + Length < 0)
            Active = false;
    }

    // Factory for spawning random cars
    private static readonly Color[] CarColors =
    [
        new(200, 180, 60),   // yellow taxi
        new(160, 70, 70),    // dark red
        new(80, 80, 100),    // gray sedan
        new(60, 100, 140),   // dark blue
        new(140, 120, 80),   // tan
    ];

    public static Car SpawnRandom(int mapWidth, int[] roadRows)
    {
        // Right-side driving: upper rows go left, lower rows go right
        // roadRows expected [6,7,8]: rows 6-7 leftward, row 8 rightward
        int rowIdx = Rng.Next(roadRows.Length);
        int row = roadRows[rowIdx];
        // Upper half of road goes left, lower half goes right
        int dir = rowIdx < roadRows.Length / 2 + (roadRows.Length % 2 == 0 ? 0 : 0)
            ? -1 : 1;
        // For 3 rows: idx 0 -> left, idx 1 -> left, idx 2 -> right
        if (roadRows.Length == 3)
            dir = rowIdx <= 1 ? -1 : 1;
        else if (roadRows.Length == 2)
            dir = rowIdx == 0 ? -1 : 1;

        int startX = dir > 0 ? -(Length - 1) : mapWidth + (Length - 1);

        return new Car
        {
            Row = row,
            HeadX = startX,
            Direction = dir,
            BodyColor = CarColors[Rng.Next(CarColors.Length)],
            Speed = 0.08 + Rng.NextDouble() * 0.12,
            Active = true,
        };
    }
}
