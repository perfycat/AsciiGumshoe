# AsciiGumshoe — Copilot Instructions

## Build & Run

```sh
dotnet build
dotnet run
```

No test suite or linter is configured.

## Stack

- **.NET 10** / C# with top-level statements
- **SadConsole 10.9.0** (MonoGame host) — the rendering/input framework
- **MonoGame.Framework.DesktopGL 3.8.4.1** — must be referenced explicitly; SadConsole does not pull it in transitively

## Architecture

The game is a single-screen ASCII adventure with interconnected rooms. There is no ECS or scene graph — everything is driven by one `GameScreen : ScreenObject`.

### Room model (`Room.cs`, `RoomFactory.cs`)

Each room is a flat `string[]` ASCII map. Rooms are created as static data in `RoomFactory` and retrieved by string ID. A room can operate in two modes:

- **Top-down** (default): Player (`@`) moves with arrow keys; `Space`/`Enter` triggers nearby `Interactions`.
- **First-person** (`IsFirstPerson = true`): No player sprite or movement. Input comes from mouse clicks (`ClickTargets` / `ClickRegions`) and keyboard number keys (`KeyBindings`). Used for elevator interiors.

Room connectivity uses **walk-on exits** (`Exits` dictionary) — stepping on a tile triggers a room transition. There is no door/portal object; exits are just coordinates mapped to a target room + spawn point.

### Interaction system

`Interaction` is a record carrying a description string and optional `RoomExit`, `ScoreId`, and `ScoreValue`. Interactions are registered per-tile in `Room.Interactions`. For multi-tile furniture, **every tile** of the furniture must be registered (use loops over the bounding box). `FindNearbyInteraction` uses Manhattan distance ≤ 2.

One-time scoring uses `ScoreId` strings tracked in a `HashSet<string>` — the same ID is never awarded twice.

### Walkability

Walkability is blacklist-based: `Room.BlockingChars` lists every non-walkable character. A tile is walkable if its character is not in the set (or if it's an exit tile). When adding new map characters, decide if they block movement and update `BlockingChars` accordingly.

NPCs and cars also block player movement (checked in `GameScreen.ProcessKeyboard`).

### Screen layout (100×38 cells)

| Rows | Content |
|------|---------|
| 0–1 | Title (room name + description) |
| 2–25 | Map (room centered, separator lines at top/bottom) |
| 27–36 | Message log (word-wrapped, scrolling, 10 visible lines) |
| 37 | Score bar ("SCORE: X/1000" right-aligned) |

### Input routing in `GameScreen`

- `ProcessKeyboard`: movement, interaction, elevator key bindings, game-over restart
- `Update()`: calls `HandleMouse()` for first-person click handling, updates NPCs/cars, runs apt-204 score countdown
- Mouse handling uses `GameHost.Instance.Mouse` in `Update()` — **not** `ProcessMouse()`, which doesn't fire reliably on plain `ScreenObject`

### Game state & endings

The game has a conditional lock (Apartment 204 requires reading the office desk dossier first) and two endings triggered by a score countdown in that room. `_gameOver` blocks all input except `R` to restart. `RestartGame()` resets all state.

## SadConsole v10 Gotchas

- Configuration uses `Builder` pattern, not `Game.Configuration`.
- Window size: `SetWindowSizeInCells()`, not `SetScreenSize()`.
- `ProcessMouse` on `ScreenObject` is unreliable — read `GameHost.Instance.Mouse` in `Update()` instead.
- Pixel-to-cell conversion: `mouse.ScreenPosition.X / console.FontSize.X`.
- The em dash (`—`) renders wider than 1 cell in SadConsole's extended font. Use `--` in all player-visible text. Box-drawing characters (║═╔ etc.) render correctly at 1 cell.

## Conventions

- **Room IDs** are lowercase snake_case strings (e.g., `office`, `apt_elevator_2`).
- **Noir tone**: All player-facing text should maintain a hardboiled detective voice.
- **No Unicode in comments**: Code comments use plain ASCII only (no box-drawing or em dashes). String literals and map data use Unicode freely.
- **Tile colors**: Defined in `Theme.cs` via `GetTileColors(char)`. Add new character→color mappings there when introducing new map tiles.
- **Furniture interactions**: Always register on ALL tiles of the furniture (loop over bounding box), not a single point. This ensures adjacency detection works from any adjacent position.
- **Car lane discipline**: Upper road rows drive left, lower rows drive right. Cars check for same-lane collisions before advancing.
- **Window icon**: Set at startup via SDL2 P/Invoke (`SDL_SetWindowIcon`) since MonoGame DesktopGL doesn't expose a managed icon API. The `.exe` icon is set via `<ApplicationIcon>` in the csproj.
