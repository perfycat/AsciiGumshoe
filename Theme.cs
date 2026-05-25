using SadRogue.Primitives;

namespace AsciiGumshoe;

public static class Theme
{
    // Backgrounds
    public static readonly Color VoidBg = new(8, 8, 12);
    public static readonly Color FloorBg = new(18, 18, 26);
    public static readonly Color FloorFg = new(65, 60, 75);

    // Walls & Structure
    public static readonly Color WallFg = new(120, 110, 90);
    public static readonly Color WallBg = new(35, 32, 26);
    public static readonly Color DoorFrameFg = new(170, 145, 85);

    // Furniture
    public static readonly Color FurnitureFg = new(140, 125, 90);
    public static readonly Color FurnitureFillFg = new(75, 65, 45);
    public static readonly Color FurnitureFillBg = new(28, 25, 18);

    // Window
    public static readonly Color WindowFg = new(70, 90, 130);
    public static readonly Color WindowBg = new(25, 35, 55);

    // Decorations
    public static readonly Color DecoFg = new(190, 160, 80);
    public static readonly Color NeonFg = new(230, 70, 70);
    public static readonly Color NeonBlueFg = new(80, 110, 220);

    // Player
    public static readonly Color PlayerFg = new(255, 220, 60);
    public static readonly Color PlayerBg = FloorBg;

    // Text
    public static readonly Color NarrativeFg = new(230, 195, 100);
    public static readonly Color NarrativeDimFg = new(170, 150, 90);
    public static readonly Color TitleFg = new(255, 230, 140);
    public static readonly Color SubtitleFg = new(160, 148, 110);
    public static readonly Color InteractHintFg = new(130, 130, 155);

    // Separator
    public static readonly Color SepFg = new(70, 62, 45);

    // Score
    public static readonly Color ScoreLabelFg = new(130, 120, 90);
    public static readonly Color ScoreValueFg = new(230, 195, 100);

    // Street / Outdoors
    public static readonly Color AsphaltFg = new(60, 58, 65);
    public static readonly Color AsphaltBg = new(22, 22, 28);
    public static readonly Color SidewalkFg = new(95, 90, 80);

    // Elevator
    public static readonly Color MetalFg = new(130, 135, 145);
    public static readonly Color MetalBg = new(35, 37, 40);
    public static readonly Color ButtonFg = new(230, 210, 60);
    public static readonly Color ActiveButtonFg = new(255, 240, 80);
    public static readonly Color ActiveButtonBg = new(60, 55, 20);
    public static readonly Color ClickHoverBg = new(55, 50, 35);
    public static readonly Color DoorPanelFg = new(90, 95, 100);
    public static readonly Color DoorPanelBg = new(30, 32, 35);

    public static (Color Foreground, Color Background) GetTileColors(char tile)
    {
        return tile switch
        {
            '·' => (FloorFg, FloorBg),
            '║' or '═' or '╔' or '╗' or '╚' or '╝' or '╠' or '╣' or '╦' or '╩' or '╬'
                => (WallFg, WallBg),
            '╡' or '╞' or '╤' or '╧'
                => (DoorFrameFg, WallBg),
            '┌' or '┐' or '└' or '┘' or '─' or '│'
                => (FurnitureFg, FloorBg),
            '▒' => (FurnitureFillFg, FurnitureFillBg),
            '░' => (WindowFg, WindowBg),
            '♠' or '☼' or '♦' or '◘' or '♫'
                => (DecoFg, FloorBg),
            '△' or '▽' or '○' or '●'
                => (ButtonFg, MetalBg),
            '▓' => (MetalFg, MetalBg),
            '█' => (WallFg, WallFg),
            '~' => (NeonFg, FloorBg),
            '*' => (NeonBlueFg, FloorBg),
            ',' => (AsphaltFg, AsphaltBg),
            ':' => (SidewalkFg, AsphaltBg),
            '¤' => (new Color(200, 160, 50), FloorBg),
            _ when char.IsLetterOrDigit(tile) => (new Color(90, 82, 65), FloorBg),
            ' ' => (VoidBg, VoidBg),
            _ => (new Color(100, 100, 115), FloorBg),
        };
    }
}
