using SadConsole;
using SadConsole.Input;
using SadRogue.Primitives;
using Console = SadConsole.Console;

namespace AsciiGumshoe;

public class GameScreen : ScreenObject
{
    private const int ScreenWidth = 100;
    private const int ScreenHeight = 38;

    private const int TitleHeight = 2;
    private const int MapTop = 3;
    private const int MapHeight = 22;
    private const int SepRow = 26;
    private const int MsgTop = 27;
    private const int MsgHeight = 10;
    private const int ScoreRow = 37;

    private readonly Console _titleConsole;
    private readonly Console _mapConsole;
    private readonly Console _msgConsole;
    private readonly Console _scoreConsole;

    private Room _currentRoom;
    private Point _playerPos;
    private readonly List<(string Text, Color Color)> _messages = [];
    private bool _needsRedraw = true;
    private Point? _hoveredClickTarget;
    private int _score;
    private readonly HashSet<string> _awardedScores = [];
    private bool _gameOver;
    private double _apt204Timer;
    private bool _inApt204;
    private double _carSpawnTimer;
    private static readonly Random _rng = new();

    public GameScreen()
    {
        _currentRoom = RoomFactory.GetRoom("office");
        _playerPos = _currentRoom.PlayerStart;

        // Title area
        _titleConsole = new Console(ScreenWidth, TitleHeight);
        _titleConsole.Position = new Point(0, 0);
        _titleConsole.Surface.DefaultBackground = Theme.VoidBg;
        _titleConsole.Surface.Clear();
        Children.Add(_titleConsole);

        // Map area
        _mapConsole = new Console(ScreenWidth, MapHeight + 2); // +2 for separators
        _mapConsole.Position = new Point(0, TitleHeight);
        _mapConsole.Surface.DefaultBackground = Theme.VoidBg;
        _mapConsole.Surface.Clear();
        Children.Add(_mapConsole);

        // Message area
        _msgConsole = new Console(ScreenWidth, MsgHeight);
        _msgConsole.Position = new Point(0, MsgTop);
        _msgConsole.Surface.DefaultBackground = Theme.VoidBg;
        _msgConsole.Surface.Clear();
        Children.Add(_msgConsole);

        // Score bar
        _scoreConsole = new Console(ScreenWidth, 1);
        _scoreConsole.Position = new Point(0, ScoreRow);
        _scoreConsole.Surface.DefaultBackground = Theme.VoidBg;
        _scoreConsole.Surface.Clear();
        Children.Add(_scoreConsole);

        AddMessage("The rain hasn't stopped in three days. Neither has the whiskey.", Theme.NarrativeFg);
        AddMessage("You sit in your office, waiting for a case that doesn't come.", Theme.NarrativeDimFg);
        AddMessage("", Theme.VoidBg);
        AddMessage("[Arrow keys] Move  [Space] Interact  [L] Look around", Theme.InteractHintFg);

        IsFocused = true;
        UseMouse = true;
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        bool handled = false;

        // Restart
        if (_gameOver)
        {
            if (keyboard.IsKeyPressed(Keys.R))
            {
                RestartGame();
                handled = true;
            }
            if (_needsRedraw) Redraw();
            return handled || base.ProcessKeyboard(keyboard);
        }

        // Movement (disabled in first-person rooms)
        if (!_currentRoom.IsFirstPerson)
        {
            Point delta = Point.None;
            if (keyboard.IsKeyPressed(Keys.Up) || keyboard.IsKeyPressed(Keys.W))
                delta = new Point(0, -1);
            else if (keyboard.IsKeyPressed(Keys.Down) || keyboard.IsKeyPressed(Keys.S))
                delta = new Point(0, 1);
            else if (keyboard.IsKeyPressed(Keys.Left) || keyboard.IsKeyPressed(Keys.A))
                delta = new Point(-1, 0);
            else if (keyboard.IsKeyPressed(Keys.Right) || keyboard.IsKeyPressed(Keys.D))
                delta = new Point(1, 0);

            if (delta != Point.None)
            {
                Point newPos = _playerPos + delta;
                bool npcBlocking = _currentRoom.Npcs.Any(n => n.Position == newPos);
                bool carBlocking = _currentRoom.Cars.Any(c => c.Active && c.Row == newPos.Y && c.OccupiesColumn(newPos.X));
                if (!npcBlocking && !carBlocking && _currentRoom.IsWalkable(newPos.X, newPos.Y))
                {
                    _playerPos = newPos;
                    _needsRedraw = true;

                    // Check for walk-on exit
                    var exit = _currentRoom.GetExit(newPos);
                    if (exit.HasValue)
                    {
                        // Block movement onto locked exits
                        if (exit.Value.TargetRoomId == "apt_204" && !_awardedScores.Contains("office_desk_dossier"))
                        {
                            _playerPos = _playerPos - delta;
                            AddMessage("The door is locked. You have no reason to be here -- yet.", Theme.NarrativeDimFg);
                        }
                        else
                        {
                            TransitionToRoom(exit.Value);
                        }
                    }
                }
                handled = true;
            }

            // Interact
            if (keyboard.IsKeyPressed(Keys.Space) || keyboard.IsKeyPressed(Keys.Enter))
            {
                // Check NPCs first (distance <= 2)
                Npc? nearestNpc = null;
                int npcDist = int.MaxValue;
                foreach (var npc in _currentRoom.Npcs)
                {
                    int d = Math.Abs(npc.Position.X - _playerPos.X) + Math.Abs(npc.Position.Y - _playerPos.Y);
                    if (d <= 2 && d < npcDist)
                    {
                        nearestNpc = npc;
                        npcDist = d;
                    }
                }

                if (nearestNpc != null)
                {
                    AddMessage(nearestNpc.NextDialog(), Theme.NarrativeFg);
                }
                else
                {
                    var interaction = _currentRoom.FindNearbyInteraction(_playerPos);
                    if (interaction != null)
                    {
                        HandleInteraction(interaction);
                    }
                    else
                    {
                        AddMessage("Nothing to interact with here.", Theme.NarrativeDimFg);
                    }
                }
                _needsRedraw = true;
                handled = true;
            }
        }
        else
        {
            // First-person room key bindings (elevator buttons)
            foreach (var (key, interaction) in _currentRoom.KeyBindings)
            {
                if (keyboard.IsKeyPressed(key))
                {
                    HandleInteraction(interaction);
                    handled = true;
                    break;
                }
            }
        }

        // Look around
        if (keyboard.IsKeyPressed(Keys.L))
        {
            AddMessage(_currentRoom.Description, Theme.NarrativeFg);
            _needsRedraw = true;
            handled = true;
        }

        if (_needsRedraw)
            Redraw();

        return handled || base.ProcessKeyboard(keyboard);
    }

    private void TransitionToRoom(RoomExit exit)
    {
        // Lock apt 204 unless the player has read the dossier
        if (exit.TargetRoomId == "apt_204" && !_awardedScores.Contains("office_desk_dossier"))
        {
            AddMessage("The door is locked. You have no reason to be here -- yet.", Theme.NarrativeDimFg);
            _needsRedraw = true;
            return;
        }

        if (exit.Message != null)
            AddMessage(exit.Message, Theme.NarrativeFg);

        // Leaving apt 204 -- you win
        if (_inApt204 && exit.TargetRoomId != "apt_204")
        {
            _score = 1000;
            _gameOver = true;
            _inApt204 = false;
            AddMessage("You turn and walk out. Dead clients don't pay bills.", Theme.NarrativeFg);
            AddMessage("", Theme.VoidBg);
            AddMessage("═══ YOU WIN ═══", Theme.TitleFg);
            AddMessage("[Press R to restart]", Theme.InteractHintFg);
            _currentRoom = RoomFactory.GetRoom(exit.TargetRoomId);
            _playerPos = exit.SpawnPosition;
            _needsRedraw = true;
            return;
        }

        _currentRoom = RoomFactory.GetRoom(exit.TargetRoomId);
        _playerPos = exit.SpawnPosition;
        _hoveredClickTarget = null;
        _needsRedraw = true;

        // Entering apt 204
        if (exit.TargetRoomId == "apt_204" && !_inApt204)
        {
            _inApt204 = true;
            _apt204Timer = 0;
            if (_awardedScores.Add("apt_204_enter"))
                _score += 10;
            AddMessage("The smell hits you first. Then you see her -- Vivian Morrow, sprawled across the bed. Dead.", Theme.NarrativeFg);
            AddMessage("Your client won't be introducing anyone. The case just got personal.", Theme.NarrativeFg);
        }

        if (_currentRoom.IsFirstPerson)
        {
            AddMessage("[Press 1-3 or click buttons to select a floor, or click the doors to exit]", Theme.InteractHintFg);
        }
    }

    private void HandleMouse()
    {
        if (!_currentRoom.IsFirstPerson) return;
        if (_currentRoom.ClickTargets.Count == 0 && _currentRoom.ClickRegions.Count == 0) return;

        var mouse = GameHost.Instance.Mouse;
        var fontSize = _mapConsole.FontSize;

        // FontSize is the actual pixel size per cell
        int pixelW = fontSize.X;
        int pixelH = fontSize.Y;
        if (pixelW <= 0) pixelW = _mapConsole.Font.GlyphWidth;
        if (pixelH <= 0) pixelH = _mapConsole.Font.GlyphHeight;

        // Convert screen pixels to global cell coords
        int cellX = mouse.ScreenPosition.X / pixelW;
        int cellY = mouse.ScreenPosition.Y / pixelH;

        // Convert to room-local coords
        int offsetX = (ScreenWidth - _currentRoom.Width) / 2;
        int offsetY = (MapHeight - _currentRoom.Height) / 2 + 1 + _mapConsole.Position.Y;
        int roomX = cellX - offsetX;
        int roomY = cellY - offsetY;
        var roomPoint = new Point(roomX, roomY);

        // Update hover state
        Point? newHover = _currentRoom.ClickTargets.ContainsKey(roomPoint) ? roomPoint : null;
        if (_hoveredClickTarget != newHover)
        {
            _hoveredClickTarget = newHover;
            _needsRedraw = true;
        }

        // Handle click
        if (mouse.LeftClicked)
        {
            Interaction? clicked = null;

            if (_currentRoom.ClickTargets.TryGetValue(roomPoint, out var target))
                clicked = target;
            else
            {
                foreach (var region in _currentRoom.ClickRegions)
                {
                    if (region.Contains(roomPoint))
                    {
                        clicked = region.Action;
                        break;
                    }
                }
            }

            if (clicked != null)
            {
                HandleInteraction(clicked);
                _needsRedraw = true;
            }
        }
    }

    private void HandleInteraction(Interaction interaction)
    {
        AddMessage(interaction.Description, Theme.NarrativeFg);

        if (interaction.ScoreId != null && interaction.ScoreValue > 0
            && _awardedScores.Add(interaction.ScoreId))
        {
            _score += interaction.ScoreValue;
        }

        if (interaction.Exit.HasValue)
            TransitionToRoom(interaction.Exit.Value);

        _needsRedraw = true;
    }

    private void RestartGame()
    {
        _currentRoom = RoomFactory.GetRoom("office");
        _playerPos = _currentRoom.PlayerStart;
        _score = 0;
        _gameOver = false;
        _inApt204 = false;
        _apt204Timer = 0;
        _hoveredClickTarget = null;
        _awardedScores.Clear();
        _messages.Clear();
        _carSpawnTimer = 0;

        AddMessage("The rain hasn't stopped in three days. Neither has the whiskey.", Theme.NarrativeFg);
        AddMessage("You sit in your office, waiting for a case that doesn't come.", Theme.NarrativeDimFg);
        AddMessage("", Theme.VoidBg);
        AddMessage("[Arrow keys] Move  [Space] Interact  [L] Look around", Theme.InteractHintFg);
        _needsRedraw = true;
    }

    private void AddMessage(string text, Color color)
    {
        // Word-wrap long messages to fit the console width
        int maxWidth = ScreenWidth - 4;
        if (text.Length <= maxWidth)
        {
            _messages.Add((text, color));
        }
        else
        {
            // Simple word wrap
            var words = text.Split(' ');
            string line = "";
            foreach (var word in words)
            {
                if (line.Length + word.Length + 1 > maxWidth)
                {
                    _messages.Add((line.TrimEnd(), color));
                    line = word + " ";
                }
                else
                {
                    line += word + " ";
                }
            }
            if (line.Trim().Length > 0)
                _messages.Add((line.TrimEnd(), color));
        }

        // Keep message buffer bounded
        while (_messages.Count > 200)
            _messages.RemoveAt(0);
    }

    private void Redraw()
    {
        _needsRedraw = false;
        DrawTitle();
        DrawMap();
        DrawMessages();
        DrawScore();
    }

    private void DrawTitle()
    {
        _titleConsole.Surface.Clear();

        // Room name centered
        string name = $"── {_currentRoom.Name} ──";
        int x = (ScreenWidth - name.Length) / 2;
        _titleConsole.Surface.Print(Math.Max(0, x), 0, name, Theme.TitleFg, Theme.VoidBg);

        // Description centered
        string desc = _currentRoom.Description;
        x = (ScreenWidth - desc.Length) / 2;
        _titleConsole.Surface.Print(Math.Max(0, x), 1, desc, Theme.SubtitleFg, Theme.VoidBg);

        _titleConsole.IsDirty = true;
    }

    private void DrawMap()
    {
        // Clear with void
        for (int y = 0; y < _mapConsole.Surface.Height; y++)
            for (int x = 0; x < _mapConsole.Surface.Width; x++)
                _mapConsole.Surface.SetGlyph(x, y, ' ', Theme.VoidBg, Theme.VoidBg);

        // Draw separator at top
        for (int x = 0; x < ScreenWidth; x++)
            _mapConsole.Surface.SetGlyph(x, 0, '─', Theme.SepFg, Theme.VoidBg);

        // Draw separator at bottom
        for (int x = 0; x < ScreenWidth; x++)
            _mapConsole.Surface.SetGlyph(x, MapHeight + 1, '─', Theme.SepFg, Theme.VoidBg);

        // Center room in map area
        int offsetX = (ScreenWidth - _currentRoom.Width) / 2;
        int offsetY = (MapHeight - _currentRoom.Height) / 2 + 1; // +1 for top separator

        // Draw room tiles
        for (int ry = 0; ry < _currentRoom.Height; ry++)
        {
            for (int rx = 0; rx < _currentRoom.Width; rx++)
            {
                char tile = _currentRoom.GetTile(rx, ry);
                var (fg, bg) = Theme.GetTileColors(tile);

                int sx = offsetX + rx;
                int sy = offsetY + ry;

                if (sx >= 0 && sx < ScreenWidth && sy >= 0 && sy < _mapConsole.Surface.Height)
                {
                    _mapConsole.Surface.SetGlyph(sx, sy, tile, fg, bg);
                }
            }
        }

        // Draw interaction hints (subtle markers near interactable objects)
        if (!_currentRoom.IsFirstPerson)
        {
            foreach (var kvp in _currentRoom.Interactions)
            {
                var pos = kvp.Key;
                int dist = Math.Abs(pos.X - _playerPos.X) + Math.Abs(pos.Y - _playerPos.Y);
                if (dist <= 2)
                {
                    int sx = offsetX + pos.X;
                    int sy = offsetY + pos.Y;
                    if (sx >= 0 && sx < ScreenWidth && sy >= 0 && sy < _mapConsole.Surface.Height)
                    {
                        var existingGlyph = _mapConsole.Surface[sx, sy];
                        _mapConsole.Surface.SetGlyph(sx, sy, existingGlyph.Glyph,
                            existingGlyph.Foreground,
                            new Color(50, 45, 30));
                    }
                }
            }
        }

        // Draw hover highlight for clickable targets in first-person rooms
        if (_currentRoom.IsFirstPerson && _hoveredClickTarget.HasValue)
        {
            var hp = _hoveredClickTarget.Value;
            int sx = offsetX + hp.X;
            int sy = offsetY + hp.Y;
            if (sx >= 0 && sx < ScreenWidth && sy >= 0 && sy < _mapConsole.Surface.Height)
            {
                var existingGlyph = _mapConsole.Surface[sx, sy];
                _mapConsole.Surface.SetGlyph(sx, sy, existingGlyph.Glyph,
                    Theme.ActiveButtonFg, Theme.ClickHoverBg);
            }
            // Also highlight the adjacent char (button indicator + number are paired)
            int pairX = hp.X == 41 ? 42 : (hp.X == 42 ? 41 : -1);
            if (pairX >= 0)
            {
                int sx2 = offsetX + pairX;
                if (sx2 >= 0 && sx2 < ScreenWidth)
                {
                    var eg = _mapConsole.Surface[sx2, sy];
                    _mapConsole.Surface.SetGlyph(sx2, sy, eg.Glyph,
                        Theme.ActiveButtonFg, Theme.ClickHoverBg);
                }
            }
        }

        // Draw NPCs
        if (!_currentRoom.IsFirstPerson)
        {
            foreach (var npc in _currentRoom.Npcs)
            {
                int nx = offsetX + npc.Position.X;
                int ny = offsetY + npc.Position.Y;
                if (nx >= 0 && nx < ScreenWidth && ny >= 0 && ny < _mapConsole.Surface.Height)
                {
                    _mapConsole.Surface.SetGlyph(nx, ny, npc.Glyph, npc.Color, FloorBg(npc.Position));
                }
            }
        }

        // Draw cars
        if (!_currentRoom.IsFirstPerson)
        {
            foreach (var car in _currentRoom.Cars)
            {
                if (!car.Active) continue;
                int cy = offsetY + car.Row;
                if (cy < 0 || cy >= _mapConsole.Surface.Height) continue;

                var headlightColor = car.Honking ? Theme.NeonFg : new Color(255, 240, 140);

                foreach (var (tileX, glyph) in car.GetTiles())
                {
                    int cx = offsetX + tileX;
                    if (cx >= 0 && cx < ScreenWidth)
                    {
                        bool isHead = (glyph == '>' || glyph == '<');
                        var fg = isHead ? headlightColor : car.BodyColor;
                        _mapConsole.Surface.SetGlyph(cx, cy, glyph, fg, Theme.AsphaltBg);
                    }
                }

                // Draw "HONK!" above the car when honking
                if (car.Honking)
                {
                    int hx = offsetX + car.HeadX;
                    int hy = cy - 1;
                    if (hy >= 0 && hx >= 0 && hx + 4 < ScreenWidth)
                    {
                        string honk = "HONK!";
                        for (int i = 0; i < honk.Length; i++)
                        {
                            int sx = hx + i - 2;
                            if (sx >= 0 && sx < ScreenWidth)
                                _mapConsole.Surface.SetGlyph(sx, hy, honk[i], Theme.NeonFg, Theme.AsphaltBg);
                        }
                    }
                }
            }
        }

        // Draw player (only in non-first-person rooms)
        if (!_currentRoom.IsFirstPerson)
        {
            int px = offsetX + _playerPos.X;
            int py = offsetY + _playerPos.Y;
            if (px >= 0 && px < ScreenWidth && py >= 0 && py < _mapConsole.Surface.Height)
            {
                _mapConsole.Surface.SetGlyph(px, py, '@', Theme.PlayerFg, Theme.PlayerBg);
            }
        }

        _mapConsole.IsDirty = true;
    }

    private void DrawMessages()
    {
        _msgConsole.Surface.Clear();

        // Draw messages from bottom up (most recent at bottom)
        int displayLines = MsgHeight - 1; // leave one line for padding
        int startIdx = Math.Max(0, _messages.Count - displayLines);

        for (int i = startIdx; i < _messages.Count; i++)
        {
            var (text, color) = _messages[i];
            int row = i - startIdx;
            _msgConsole.Surface.Print(2, row, text, color, Theme.VoidBg);
        }

        _msgConsole.IsDirty = true;
    }

    private Color FloorBg(Point pos)
    {
        char tile = _currentRoom.GetTile(pos.X, pos.Y);
        var (_, bg) = Theme.GetTileColors(tile);
        return bg;
    }

    private void DrawScore()
    {
        _scoreConsole.Surface.Clear();

        string label = "SCORE: ";
        string value = $"{_score}/1000";
        int totalLen = label.Length + value.Length;
        int x = ScreenWidth - totalLen - 2;

        _scoreConsole.Surface.Print(x, 0, label, Theme.ScoreLabelFg, Theme.VoidBg);
        _scoreConsole.Surface.Print(x + label.Length, 0, value, Theme.ScoreValueFg, Theme.VoidBg);

        _scoreConsole.IsDirty = true;
    }

    public override void Update(TimeSpan delta)
    {
        base.Update(delta);

        if (!_gameOver)
            HandleMouse();

        // Update NPCs
        if (!_gameOver && _currentRoom.Npcs.Count > 0)
        {
            foreach (var npc in _currentRoom.Npcs)
            {
                // Don't let NPCs walk onto the player
                var oldPos = npc.Position;
                npc.Update(delta.TotalSeconds, _currentRoom);
                if (npc.Position == _playerPos)
                    npc.Position = oldPos;
                // Don't let NPCs overlap each other
                foreach (var other in _currentRoom.Npcs)
                {
                    if (other != npc && other.Position == npc.Position)
                    {
                        npc.Position = oldPos;
                        break;
                    }
                }
            }
            _needsRedraw = true;
        }

        // Update and spawn cars
        if (!_gameOver && _currentRoom.RoadRows.Length > 0)
        {
            // Spawn new cars occasionally
            _carSpawnTimer += delta.TotalSeconds;
            double spawnInterval = 2.0 + _rng.NextDouble() * 3.0;
            if (_carSpawnTimer >= spawnInterval)
            {
                _carSpawnTimer = 0;
                if (_currentRoom.Cars.Count < 4)
                {
                    var car = Car.SpawnRandom(_currentRoom.Width, _currentRoom.RoadRows);
                    // Don't spawn on a row that already has a car nearby
                    bool rowClear = !_currentRoom.Cars.Any(c =>
                        c.Active && c.Row == car.Row &&
                        Math.Abs(c.HeadX - car.HeadX) < Car.Length + 4);
                    if (rowClear)
                        _currentRoom.Cars.Add(car);
                }
            }

            // Update existing cars
            bool anyHonking = false;
            foreach (var car in _currentRoom.Cars)
            {
                car.Update(delta.TotalSeconds, _playerPos, _currentRoom.Width, _currentRoom.Cars);
                if (car.Honking) anyHonking = true;
            }

            // Show honk message (throttled)
            if (anyHonking && (_messages.Count == 0 || !_messages[^1].Text.Contains("HONK")))
            {
                AddMessage("HONK! HONK! A car blares its horn at you. Get out of the road!", Theme.NeonFg);
            }

            // Remove inactive cars
            _currentRoom.Cars.RemoveAll(c => !c.Active);
            _needsRedraw = true;
        }

        // Score countdown in apt 204
        if (_inApt204 && !_gameOver)
        {
            _apt204Timer += delta.TotalSeconds;
            if (_apt204Timer >= 1.0)
            {
                int ticks = (int)_apt204Timer;
                _apt204Timer -= ticks;
                _score = Math.Max(0, _score - ticks);
                _needsRedraw = true;

                if (_score <= 0)
                {
                    _score = 0;
                    _gameOver = true;
                    _inApt204 = false;
                    AddMessage("You never learned the lesson that curiosity killed the cat.", Theme.NarrativeFg);
                    AddMessage("", Theme.VoidBg);
                    AddMessage("═══ GAME OVER ═══", Theme.NeonFg);
                    AddMessage("[Press R to restart]", Theme.InteractHintFg);
                }
            }
        }

        if (_needsRedraw)
            Redraw();
    }
}
