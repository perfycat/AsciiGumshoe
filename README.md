# AsciiGumshoe

A noir detective ASCII adventure game built with [SadConsole](https://github.com/Thraka/SadConsole) and .NET 10.

You play as Murphy, a down-on-his-luck private eye waiting for a case in a rain-soaked city. Navigate interconnected rooms, interact with objects and characters, and follow the trail to its grim conclusion.

## Screenshots

The game renders entirely in ASCII using SadConsole's extended font — box-drawing characters for walls, Unicode symbols for furniture, and the classic `@` for the player.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

## Build & Run

```sh
dotnet build
dotnet run
```

## Controls

| Key | Action |
|-----|--------|
| Arrow keys / WASD | Move |
| Space / Enter | Interact with nearby objects and NPCs |
| L | Look around (room description) |
| 1-3 | Select elevator floor (in elevators) |
| R | Restart (after game over) |

In elevator rooms, you can also **click** floor buttons or the doors with the mouse.

## Game World

- **Murphy Investigations** — Your office on the 3rd floor. Search your desk for the case file.
- **Office Building** — Hallway, elevator, and lobby leading to the street.
- **Rain-Slicked Street** — NPCs wander the sidewalks, cars drive past. Bar Noir and a pawn shop line the south side.
- **Blackwood Arms Apartments** — Lobby, elevator, and the second-floor hallway leading to Room 204.

## Architecture

The game is a single `GameScreen` driving all rendering and input. Rooms are static ASCII maps defined in `RoomFactory`, connected via walk-on exit tiles. See [`.github/copilot-instructions.md`](.github/copilot-instructions.md) for detailed architecture notes.

| File | Purpose |
|------|---------|
| `Program.cs` | Entry point, SadConsole configuration, window icon setup |
| `GameScreen.cs` | Main game loop — rendering, input, room transitions, scoring |
| `Room.cs` | Room data model, walkability, interaction lookup |
| `RoomFactory.cs` | All room definitions with ASCII maps and interactions |
| `Theme.cs` | Noir color palette and tile-to-color mapping |
| `Npc.cs` | Street NPCs with wandering AI and dialog |
| `Car.cs` | Cars that drive across the street and honk at jaywalkers |

## License

See repository license.