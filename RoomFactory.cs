using SadConsole.Input;
using SadRogue.Primitives;

namespace AsciiGumshoe;

public static class RoomFactory
{
    private static readonly Dictionary<string, Room> Rooms = [];

    public static Room GetRoom(string id)
    {
        if (Rooms.Count == 0) BuildAll();
        return Rooms[id];
    }

    private static void BuildAll()
    {
        Register(CreateOffice());
        Register(CreateOfficeHallway());
        Register(CreateOfficeElevator3());
        Register(CreateOfficeElevator1());
        Register(CreateOfficeLobby());
        Register(CreateStreet());
        Register(CreateAptLobby());
        Register(CreateAptElevator1());
        Register(CreateAptElevator2());
        Register(CreateAptHallway());
        Register(CreateApt204());
    }

    private static void Register(Room room) => Rooms[room.Id] = room;

    // -----
    // Room 1: Detective's Office
    // -----
    private static Room CreateOffice()
    {
        string[] map =
        [
            "╔════════════════════════════╗",
            "║·░░░░░░·┌──────┐···········║",
            "║·░░░░░░·│▒▒▒▒▒▒│···········║",
            "║·░░░░░░·└──────┘···········║",
            "║····························║",
            "║····························║",
            "║··┌──┐··············┌────┐·║",
            "║··│▒▒│··············│▒▒▒▒│·║",
            "║··└──┘··············│▒▒▒▒│·║",
            "║····················└────┘·║",
            "║··♠····················☼···║",
            "║····························║",
            "║····························║",
            "╚═════════════╡··╞══════════╝",
        ];

        var deskText = new Interaction(
            "Your desk. Bourbon stains ring the wood like tree rings counting bad years. A half-empty bottle sits next to a fresh dossier -- last night's client, a woman named Vivian Morrow. She thinks somebody is trying to kill her. You're to meet her at her place in the apartments across the street, Room 204. She'll introduce you to her ex-husband -- says he knows more than he's letting on.",
            ScoreId: "office_desk_dossier", ScoreValue: 10);

        var windowText = new Interaction("Rain streaks down the grimy window. The neon signs of the city bleed through the glass like watercolors.");
        var cabinetText = new Interaction("The filing cabinet. Mostly cold cases. Each folder a story that ended wrong.");
        var bookshelfText = new Interaction(
            "Law books you never read and a few dime novels you did. A layer of dust tells the truth about your practice. You can almost hear your deceased partner's voice: \"Dead clients don't pay bills.\"",
            ScoreId: "office_bookshelf", ScoreValue: 10);
        var fedoraText = new Interaction("Your fedora hangs on the rack. A gentleman always has his hat, even when he's not feeling gentle.");
        var lampText = new Interaction("The desk lamp flickers with the building's bad wiring. The phone sits silent. It hasn't rung in days.");

        var interactions = new Dictionary<Point, Interaction>();

        // Window -- # tiles at cols 2-7, rows 1-3
        for (int wx = 2; wx <= 7; wx++)
            for (int wy = 1; wy <= 3; wy++)
                interactions[new Point(wx, wy)] = windowText;

        // Desk -- cols 9-16, rows 1-3
        for (int dx = 9; dx <= 16; dx++)
            for (int dy = 1; dy <= 3; dy++)
                interactions[new Point(dx, dy)] = deskText;

        // Filing cabinet -- cols 3-6, rows 6-8
        for (int fx = 3; fx <= 6; fx++)
            for (int fy = 6; fy <= 8; fy++)
                interactions[new Point(fx, fy)] = cabinetText;

        // Bookshelf -- cols 20-25, rows 6-9
        for (int bx = 20; bx <= 25; bx++)
            for (int by = 6; by <= 9; by++)
                interactions[new Point(bx, by)] = bookshelfText;

        // Fedora rack -- * at (3, 10)
        interactions[new Point(3, 10)] = fedoraText;

        // Desk lamp & phone -- o at (24, 10)
        interactions[new Point(24, 10)] = lampText;

        return new Room
        {
            Id = "office",
            Name = "DETECTIVE'S OFFICE",
            Description = "Third floor. The rain hasn't stopped in three days.",
            Map = NormalizeMap(map),
            PlayerStart = new Point(15, 8),
            Exits = new()
            {
                [new Point(15, 13)] = new RoomExit("office_hallway", new Point(24, 8), "You step into the hallway. Fluorescent lights hum overhead."),
                [new Point(16, 13)] = new RoomExit("office_hallway", new Point(24, 8)),
            },
            Interactions = interactions,
        };
    }

    // -----
    // Room 2: Office Building Hallway (3rd floor)
    //
    //  Top wall doors (row 0):  301 @ (4,5)  302 @ (14,15)  303 @ (24,25)  304 @ (34,35)  305 @ (44,45)
    //  Bot wall doors (row 9):  306 @ (4,5)  307 @ (14,15)  OFFICE @ (24,25)  ELEVATOR @ (44,45)
    // -----
    private static Room CreateOfficeHallway()
    {
        string[] map =
        [
            "══╡··╞══════╡··╞══════╡··╞══════╡··╞══════╡··╞════",
            "···301·······302·······303·······304·······305·····",
            "··················································",
            "··················································",
            "·····················♦····························",
            "··················································",
            "··················································",
            "···306·······307·····YOUR·OFFICE·····ELEVATOR·····",
            "··················································",
            "══╡··╞══════╡··╞══════╡··╞══════════════╡····╞════",
        ];

        return new Room
        {
            Id = "office_hallway",
            Name = "OFFICE BUILDING - 3RD FLOOR",
            Description = "A dim hallway. Most tenants left months ago.",
            Map = NormalizeMap(map),
            PlayerStart = new Point(24, 8),
            Exits = new()
            {
                [new Point(23, 9)] = new RoomExit("office", new Point(15, 12), "You step back into your office. It smells like stale coffee and regret."),
                [new Point(24, 9)] = new RoomExit("office", new Point(15, 12)),
                [new Point(41, 9)] = new RoomExit("office_elevator_3", new Point(0, 0), "The elevator doors grind open reluctantly."),
                [new Point(42, 9)] = new RoomExit("office_elevator_3", new Point(0, 0)),
                [new Point(43, 9)] = new RoomExit("office_elevator_3", new Point(0, 0)),
                [new Point(44, 9)] = new RoomExit("office_elevator_3", new Point(0, 0)),
            },
            Interactions = new()
            {
                [new Point(4, 1)] = new Interaction("Room 301. Locked. A faded nameplate reads 'ACME IMPORTS'. Nobody's imported anything in years."),
                [new Point(14, 1)] = new Interaction("Room 302. Locked. You hear nothing. Not even silence -- just absence."),
                [new Point(24, 1)] = new Interaction("Room 303. Locked tight. A notice from the landlord is taped to the door."),
                [new Point(34, 1)] = new Interaction("Room 304. Locked. Through the frosted glass you can make out overturned furniture."),
                [new Point(44, 1)] = new Interaction("Room 305. Locked. The door handle is cold to the touch."),
                [new Point(4, 8)] = new Interaction("Room 306. Locked. A smell of old cigarettes seeps under the door."),
                [new Point(14, 8)] = new Interaction("Room 307. Locked. The 7 is hanging crooked, like it gave up."),
                [new Point(21, 4)] = new Interaction("A potted plant, somehow still alive. The only thing thriving in this building."),
            }
        };
    }

    // -----
    // Elevator Map Helper
    //   First-person view: doors (cols 4-39), button panel (col 41-42)
    //   Button 3: row 6, Button 2: row 8, Button 1: row 10
    //   Door area: cols 4-39, rows 5-13
    // -----
    private static string[] ElevatorMap(int currentFloor)
    {
        var b3 = currentFloor == 3 ? '●' : '○';
        var b2 = currentFloor == 2 ? '●' : '○';
        var b1 = currentFloor == 1 ? '●' : '○';
        var f = currentFloor.ToString();

        return
        [
            "╔═════════════════════════════════════════════╗",
            "║                                             ║",
            $"║              ┌──── ≡ {f} ≡ ────┐              ║",
            "║              └───────────────┘              ║",
            "║                                             ║",
            "║   ┌────────────────┐┌────────────────┐      ║",
            $"║   │▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓││▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓│ {b3}3   ║",
            "║   │▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓││▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓│      ║",
            $"║   │▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓││▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓│ {b2}2   ║",
            "║   │▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓││▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓│      ║",
            $"║   │▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓││▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓│ {b1}1   ║",
            "║   │▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓││▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓│      ║",
            "║   │▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓││▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓│      ║",
            "║   └────────────────┘└────────────────┘      ║",
            "║                                             ║",
            "╚═════════════════════════════════════════════╝",
        ];
    }

    // -----
    // Room 3a: Office Building Elevator (on floor 3)
    // -----
    private static Room CreateOfficeElevator3()
    {
        var doorExit = new Interaction(
            "The doors slide open to the third floor hallway.",
            new RoomExit("office_hallway", new Point(43, 8)));

        return new Room
        {
            Id = "office_elevator_3",
            Name = "ELEVATOR",
            Description = "A rattling steel box suspended by faith and fraying cables.",
            Map = NormalizeMap(ElevatorMap(3)),
            PlayerStart = new Point(0, 0),
            IsFirstPerson = true,
            ClickTargets = new()
            {
                [new Point(41, 6)] = new Interaction("You're already on floor 3."),
                [new Point(42, 6)] = new Interaction("You're already on floor 3."),
                [new Point(41, 8)] = new Interaction("You press 2. Nothing happens. The button is dead -- like most things in this building."),
                [new Point(42, 8)] = new Interaction("You press 2. Nothing happens. The button is dead -- like most things in this building."),
                [new Point(41, 10)] = new Interaction(
                    "You press 1. The elevator groans, shudders, and begins its descent. The floor number ticks down... 2... 1.",
                    new RoomExit("office_lobby", new Point(20, 6), "The doors grind open. Marble floors and broken promises.")),
                [new Point(42, 10)] = new Interaction(
                    "You press 1. The elevator descends with a shudder.",
                    new RoomExit("office_lobby", new Point(20, 6))),
            },
            ClickRegions =
            [
                new ClickRegion(4, 5, 39, 13, doorExit),
            ],
            KeyBindings = new()
            {
                [Keys.D3] = new Interaction("You're already on floor 3."),
                [Keys.NumPad3] = new Interaction("You're already on floor 3."),
                [Keys.D2] = new Interaction("You press 2. Nothing happens. The button is dead -- like most things in this building."),
                [Keys.NumPad2] = new Interaction("You press 2. Nothing happens. The button is dead -- like most things in this building."),
                [Keys.D1] = new Interaction(
                    "You press 1. The elevator groans, shudders, and begins its descent. The floor number ticks down... 2... 1.",
                    new RoomExit("office_lobby", new Point(20, 6), "The doors grind open. Marble floors and broken promises.")),
                [Keys.NumPad1] = new Interaction(
                    "You press 1. The elevator groans, shudders, and begins its descent. The floor number ticks down... 2... 1.",
                    new RoomExit("office_lobby", new Point(20, 6), "The doors grind open. Marble floors and broken promises.")),
            },
        };
    }

    // -----
    // Room 3b: Office Building Elevator (on floor 1)
    // -----
    private static Room CreateOfficeElevator1()
    {
        var doorExit = new Interaction(
            "The doors slide open to the lobby.",
            new RoomExit("office_lobby", new Point(20, 6)));

        return new Room
        {
            Id = "office_elevator_1",
            Name = "ELEVATOR",
            Description = "A rattling steel box suspended by faith and fraying cables.",
            Map = NormalizeMap(ElevatorMap(1)),
            PlayerStart = new Point(0, 0),
            IsFirstPerson = true,
            ClickTargets = new()
            {
                [new Point(41, 6)] = new Interaction(
                    "You press 3. The elevator lurches upward, cables singing a tune you don't trust.",
                    new RoomExit("office_hallway", new Point(43, 8), "The doors open to the third floor. Fluorescent lights hum their welcome.")),
                [new Point(42, 6)] = new Interaction(
                    "You press 3. The elevator climbs.",
                    new RoomExit("office_hallway", new Point(43, 8))),
                [new Point(41, 8)] = new Interaction("You press 2. Nothing happens. The button is dead -- like most things in this building."),
                [new Point(42, 8)] = new Interaction("You press 2. Nothing happens. The button is dead -- like most things in this building."),
                [new Point(41, 10)] = new Interaction("You're already on floor 1."),
                [new Point(42, 10)] = new Interaction("You're already on floor 1."),
            },
            ClickRegions =
            [
                new ClickRegion(4, 5, 39, 13, doorExit),
            ],
            KeyBindings = new()
            {
                [Keys.D3] = new Interaction(
                    "You press 3. The elevator lurches upward, cables singing a tune you don't trust.",
                    new RoomExit("office_hallway", new Point(43, 8), "The doors open to the third floor. Fluorescent lights hum their welcome.")),
                [Keys.NumPad3] = new Interaction(
                    "You press 3. The elevator lurches upward, cables singing a tune you don't trust.",
                    new RoomExit("office_hallway", new Point(43, 8), "The doors open to the third floor. Fluorescent lights hum their welcome.")),
                [Keys.D2] = new Interaction("You press 2. Nothing happens. The button is dead -- like most things in this building."),
                [Keys.NumPad2] = new Interaction("You press 2. Nothing happens. The button is dead -- like most things in this building."),
                [Keys.D1] = new Interaction("You're already on floor 1."),
                [Keys.NumPad1] = new Interaction("You're already on floor 1."),
            },
        };
    }

    // -----
    // Room 4: Office Building Lobby (Ground Floor)
    //   Front door: bottom-left |··| at row 11
    //   Elevator: recessed box with |··| at row 7
    // -----
    private static Room CreateOfficeLobby()
    {
        string[] map =
        [
            "╔══════════════════════════════════╗",
            "║··································║",
            "║··┌────────────┐··················║",
            "║··│▒▒FRONT▒▒▒▒│··················║",
            "║··│▒▒▒DESK▒▒▒▒│··················║",
            "║··└────────────┘········╔═════╗··║",
            "║························║·ELEV║··║",
            "║························╚╡··╞═╝··║",
            "║··································║",
            "║··♦·······························║",
            "║··································║",
            "╚╡··╞═════════════════════════════╝",
        ];

        var frontDeskText = new Interaction("The front desk. Nobody's sat here since the last receptionist quit. A dusty sign reads 'RING FOR SERVICE'.");
        var fernText = new Interaction("A wilting fern in a cracked pot. Even the plants are trying to leave this building.");

        var interactions = new Dictionary<Point, Interaction>();

        // Front desk -- cols 3-16, rows 2-5
        for (int x = 3; x <= 16; x++)
            for (int y = 2; y <= 5; y++)
                interactions[new Point(x, y)] = frontDeskText;

        // Wilting fern -- * at (3, 9)
        interactions[new Point(3, 9)] = fernText;

        return new Room
        {
            Id = "office_lobby",
            Name = "OFFICE BUILDING - LOBBY",
            Description = "Ground floor. Cracked marble and a vacant front desk.",
            Map = NormalizeMap(map),
            PlayerStart = new Point(28, 6),
            Exits = new()
            {
                [new Point(2, 11)] = new RoomExit("street", new Point(20, 4), "You push through the heavy doors into the rain."),
                [new Point(3, 11)] = new RoomExit("street", new Point(20, 4)),
                [new Point(27, 7)] = new RoomExit("office_elevator_1", new Point(0, 0), "The elevator doors grind open."),
                [new Point(28, 7)] = new RoomExit("office_elevator_1", new Point(0, 0)),
            },
            Interactions = interactions,
        };
    }

    // -----
    // Room 5: The Street
    //   Office building door: |··| at row 3, cols 20-21
    //   Apartment building door: |··| at row 3, cols 43-44
    // -----
    private static Room CreateStreet()
    {
        string[] map =
        [
            "                ┌─MURPHY──┐                ┌─BLACKWOOD─┐                ",
            "                │INVESTIG.·│                │···ARMS····│                ",
            "                │·ATIONS··│                │··········│                ",
            "                └──╡··╞───┘                └──╡··╞───┘                ",
            ":::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::",
            "·········································································",
            ",,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,",
            ",,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,",
            ",,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,",
            "·········································································",
            ":::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::",
            "         ┌──────────────┐                ┌──────────────┐              ",
            "         │  ~BAR~NOIR~  │                │  *PAWNSHOP*  │              ",
            "         └──────────────┘                └──────────────┘              ",
        ];

        var officeSignText = new Interaction("'MURPHY INVESTIGATIONS' - the letters are peeling. Your name in faded gold on a dirty window.");
        var aptSignText = new Interaction("'BLACKWOOD ARMS' - a run-down apartment complex. Your client Vivian Morrow lives in room 204.");
        var barText = new Interaction("Bar Noir. The neon sign buzzes like an angry wasp. It's closed at this hour.");
        var pawnText = new Interaction("A pawn shop. The window is full of other people's memories marked down to clear.");

        var interactions = new Dictionary<Point, Interaction>();

        // Office building -- cols 16-27, rows 0-3
        for (int x = 16; x <= 27; x++)
            for (int y = 0; y <= 3; y++)
                interactions[new Point(x, y)] = officeSignText;

        // Apartment building -- cols 40-52, rows 0-3
        for (int x = 40; x <= 52; x++)
            for (int y = 0; y <= 3; y++)
                interactions[new Point(x, y)] = aptSignText;

        // Bar Noir -- cols 9-24, rows 11-13
        for (int x = 9; x <= 24; x++)
            for (int y = 11; y <= 13; y++)
                interactions[new Point(x, y)] = barText;

        // Pawn shop -- cols 40-55, rows 11-13
        for (int x = 40; x <= 55; x++)
            for (int y = 11; y <= 13; y++)
                interactions[new Point(x, y)] = pawnText;

        return new Room
        {
            Id = "street",
            Name = "RAIN-SLICKED STREET",
            Description = "The city breathes in neon and exhales fog.",
            Map = NormalizeMap(map),
            PlayerStart = new Point(20, 5),
            Exits = new()
            {
                [new Point(20, 3)] = new RoomExit("office_lobby", new Point(2, 10), "You push through the door into the office building lobby."),
                [new Point(21, 3)] = new RoomExit("office_lobby", new Point(2, 10)),
                [new Point(43, 3)] = new RoomExit("apt_lobby", new Point(17, 10), "You enter the apartment building. It smells like boiled cabbage and secrets."),
                [new Point(44, 3)] = new RoomExit("apt_lobby", new Point(17, 10)),
                [new Point(47, 3)] = new RoomExit("apt_lobby", new Point(17, 10)),
                [new Point(48, 3)] = new RoomExit("apt_lobby", new Point(17, 10)),
            },
            Interactions = interactions,
            RoadRows = [6, 7, 8],
            Npcs =
            [
                new Npc
                {
                    Name = "EDDIE 'THE SNITCH' PALAZZO",
                    Glyph = 'E',
                    Color = new Color(180, 200, 130),
                    Position = new Point(8, 5),
                    MinRow = 5, MaxRow = 5, MinCol = 1, MaxCol = 72,
                    MoveInterval = 1.2,
                    DirectionX = 1,
                    DialogLines =
                    [
                        "Eddie glances around nervously. \"You didn't hear this from me, pal...\"",
                        "\"Shady types been going in and out of the Blackwood Arms lately. Real shady.\"",
                        "\"I seen guys in long coats, hats pulled low. They ain't delivering milk, I'll tell ya that.\"",
                        "Eddie adjusts his collar. \"We never spoke. Capisce?\"",
                    ],
                },
                new Npc
                {
                    Name = "MARLENE",
                    Glyph = 'M',
                    Color = new Color(220, 140, 160),
                    Position = new Point(55, 9),
                    MinRow = 9, MaxRow = 9, MinCol = 1, MaxCol = 72,
                    MoveInterval = 2.0,
                    DirectionX = -1,
                    DialogLines =
                    [
                        "A woman in a red coat stops. \"Another gumshoe. This city breeds 'em like rats.\"",
                        "\"You look like you could use a drink. Bar Noir's closed though. Figures.\"",
                        "She lights a cigarette. \"This neighborhood used to have class. Now it just has roaches.\"",
                        "\"Everyone's got secrets, detective. Some are just buried deeper than others.\"",
                    ],
                },
                new Npc
                {
                    Name = "OLD MAN JENKINS",
                    Glyph = 'J',
                    Color = new Color(160, 155, 140),
                    Position = new Point(35, 5),
                    MinRow = 5, MaxRow = 5, MinCol = 1, MaxCol = 72,
                    MoveInterval = 2.8,
                    DirectionX = -1,
                    DialogLines =
                    [
                        "An old man shuffles past. \"Thirty years I been walking this street. It only gets worse.\"",
                        "\"I seen things, detective. Things that'd make your fedora curl.\"",
                        "He coughs. \"The Blackwood Arms used to be a decent place. Before the rats moved in.\"",
                        "\"You want my advice? Don't go pokin' around where you ain't wanted.\"",
                    ],
                },
                new Npc
                {
                    Name = "LOUIE THE PAPERBOY",
                    Glyph = 'L',
                    Color = new Color(140, 190, 220),
                    Position = new Point(62, 9),
                    MinRow = 9, MaxRow = 9, MinCol = 1, MaxCol = 72,
                    MoveInterval = 0.8,
                    DirectionX = 1,
                    DialogLines =
                    [
                        "\"Extra! Extra! Crime wave sweeps the city! Read all about it!\"",
                        "\"Hey mister, you a cop? You look like a cop. A sad cop.\"",
                        "\"Paper's only a nickel. Best deal in this whole rotten city.\"",
                        "\"My ma says I shouldn't talk to strangers. But you don't look that strange.\"",
                    ],
                },
            ],
        };
    }

    // -----
    // Room 6: Apartment Building Lobby
    //   Front door: bottom |··|
    //   Elevator: recessed box with |··|
    // -----
    private static Room CreateAptLobby()
    {
        string[] map =
        [
            "╔════════════════════════════════╗",
            "║································║",
            "║··┌──────────┐····╔══════════╗··║",
            "║··│▒MAILBOXES│····║··ELEVATOR║··║",
            "║··│▒▒▒▒▒▒▒▒▒▒│····╚═╡··╞════╝··║",
            "║··└──────────┘··················║",
            "║································║",
            "║································║",
            "║··♦·····························║",
            "║································║",
            "║································║",
            "╚═══════════════╡··╞═════════════╝",
        ];

        var mailboxText = new Interaction("Rows of tiny mailboxes. Most have names scratched out. 204 reads 'SANTOS'. The box is overflowing.");
        var directoryText = new Interaction("A faded directory board. Half the names have been removed. Apartment 204 is listed under 'V. SANTOS'.");

        var interactions = new Dictionary<Point, Interaction>();

        // Mailboxes -- cols 3-14, rows 2-5
        for (int x = 3; x <= 14; x++)
            for (int y = 2; y <= 5; y++)
                interactions[new Point(x, y)] = mailboxText;

        // Directory board -- * at (3, 8)
        interactions[new Point(3, 8)] = directoryText;

        return new Room
        {
            Id = "apt_lobby",
            Name = "APARTMENT BUILDING - LOBBY",
            Description = "A tired lobby. The wallpaper is peeling like sunburned skin.",
            Map = NormalizeMap(map),
            PlayerStart = new Point(17, 10),
            Exits = new()
            {
                [new Point(17, 11)] = new RoomExit("street", new Point(43, 5), "You step back out into the rain."),
                [new Point(18, 11)] = new RoomExit("street", new Point(43, 5)),
                [new Point(22, 4)] = new RoomExit("apt_elevator_1", new Point(0, 0), "The elevator doors slide open with a tired sigh."),
                [new Point(23, 4)] = new RoomExit("apt_elevator_1", new Point(0, 0)),
            },
            Interactions = interactions,
        };
    }

    // -----
    // Room 7a: Apartment Building Elevator (on floor 1)
    // -----
    private static Room CreateAptElevator1()
    {
        var doorExit = new Interaction(
            "The doors slide open to the apartment lobby.",
            new RoomExit("apt_lobby", new Point(20, 5)));

        return new Room
        {
            Id = "apt_elevator_1",
            Name = "ELEVATOR",
            Description = "Smaller than the one in your building. Smells like cheap cologne.",
            Map = NormalizeMap(ElevatorMap(1)),
            PlayerStart = new Point(0, 0),
            IsFirstPerson = true,
            ClickTargets = new()
            {
                [new Point(41, 6)] = new Interaction("You press 3. Nothing happens. The button just clicks uselessly."),
                [new Point(42, 6)] = new Interaction("You press 3. Nothing happens. The button just clicks uselessly."),
                [new Point(41, 8)] = new Interaction(
                    "You press 2. The elevator shudders and climbs. Through the thin walls you can hear the building settling like old bones.",
                    new RoomExit("apt_hallway", new Point(43, 8), "The doors open to the second floor.")),
                [new Point(42, 8)] = new Interaction(
                    "You press 2. The elevator lurches upward.",
                    new RoomExit("apt_hallway", new Point(43, 8))),
                [new Point(41, 10)] = new Interaction("You're already on floor 1."),
                [new Point(42, 10)] = new Interaction("You're already on floor 1."),
            },
            ClickRegions =
            [
                new ClickRegion(4, 5, 39, 13, doorExit),
            ],
            KeyBindings = new()
            {
                [Keys.D3] = new Interaction("You press 3. Nothing happens. The button just clicks uselessly."),
                [Keys.NumPad3] = new Interaction("You press 3. Nothing happens. The button just clicks uselessly."),
                [Keys.D2] = new Interaction(
                    "You press 2. The elevator shudders and climbs. Through the thin walls you can hear the building settling like old bones.",
                    new RoomExit("apt_hallway", new Point(43, 8), "The doors open to the second floor.")),
                [Keys.NumPad2] = new Interaction(
                    "You press 2. The elevator shudders and climbs. Through the thin walls you can hear the building settling like old bones.",
                    new RoomExit("apt_hallway", new Point(43, 8), "The doors open to the second floor.")),
                [Keys.D1] = new Interaction("You're already on floor 1."),
                [Keys.NumPad1] = new Interaction("You're already on floor 1."),
            },
        };
    }
    // -----
    // Room 7b: Apartment Building Elevator (on floor 2)
    // -----
    private static Room CreateAptElevator2()
    {
        var doorExit = new Interaction(
            "The doors slide open to the second floor hallway.",
            new RoomExit("apt_hallway", new Point(43, 8)));

        return new Room
        {
            Id = "apt_elevator_2",
            Name = "ELEVATOR",
            Description = "Smaller than the one in your building. Smells like cheap cologne.",
            Map = NormalizeMap(ElevatorMap(2)),
            PlayerStart = new Point(0, 0),
            IsFirstPerson = true,
            ClickTargets = new()
            {
                [new Point(41, 6)] = new Interaction("You press 3. Nothing happens. The button just clicks uselessly."),
                [new Point(42, 6)] = new Interaction("You press 3. Nothing happens. The button just clicks uselessly."),
                [new Point(41, 8)] = new Interaction("You're already on floor 2."),
                [new Point(42, 8)] = new Interaction("You're already on floor 2."),
                [new Point(41, 10)] = new Interaction(
                    "You press 1. The elevator groans and descends.",
                    new RoomExit("apt_lobby", new Point(20, 5), "The doors open to the lobby.")),
                [new Point(42, 10)] = new Interaction(
                    "You press 1. The elevator drops.",
                    new RoomExit("apt_lobby", new Point(20, 5))),
            },
            ClickRegions =
            [
                new ClickRegion(4, 5, 39, 13, doorExit),
            ],
            KeyBindings = new()
            {
                [Keys.D3] = new Interaction("You press 3. Nothing happens. The button just clicks uselessly."),
                [Keys.NumPad3] = new Interaction("You press 3. Nothing happens. The button just clicks uselessly."),
                [Keys.D2] = new Interaction("You're already on floor 2."),
                [Keys.NumPad2] = new Interaction("You're already on floor 2."),
                [Keys.D1] = new Interaction(
                    "You press 1. The elevator groans and descends.",
                    new RoomExit("apt_lobby", new Point(20, 5), "The doors open to the lobby.")),
                [Keys.NumPad1] = new Interaction(
                    "You press 1. The elevator groans and descends.",
                    new RoomExit("apt_lobby", new Point(20, 5), "The doors open to the lobby.")),
            },
        };
    }

    // -----
    // Room 8: Apartment 2nd Floor Hallway
    //   Top doors: 201 @ (4,5)  202 @ (14,15)  203 @ (24,25)  204 @ (34,35)
    //   Bot doors: 205 @ (4,5)  206 @ (14,15)  207 @ (24,25)  ELEVATOR @ (44,45)
    // -----
    private static Room CreateAptHallway()
    {
        string[] map =
        [
            "══╡··╞══════╡··╞══════╡··╞══════╡··╞══════════════",
            "···201·······202·······203·······204···············",
            "··················································",
            "··················································",
            "··············☼···································",
            "··················································",
            "··················································",
            "···205·······206·······207···········ELEVATOR·····",
            "··················································",
            "══╡··╞══════╡··╞══════╡··╞════════════════╡····╞════",
        ];

        return new Room
        {
            Id = "apt_hallway",
            Name = "APARTMENT BUILDING - 2ND FLOOR",
            Description = "The hallway is quiet. Too quiet for a building this size.",
            Map = NormalizeMap(map),
            PlayerStart = new Point(44, 7),
            Exits = new()
            {
                [new Point(33, 0)] = new RoomExit("apt_204", new Point(12, 11), "You try the handle. It's unlocked. The door swings open with a creak."),
                [new Point(34, 0)] = new RoomExit("apt_204", new Point(12, 11)),
                [new Point(41, 9)] = new RoomExit("apt_elevator_2", new Point(0, 0), "The elevator doors open."),
                [new Point(42, 9)] = new RoomExit("apt_elevator_2", new Point(0, 0)),
                [new Point(43, 9)] = new RoomExit("apt_elevator_2", new Point(0, 0)),
                [new Point(44, 9)] = new RoomExit("apt_elevator_2", new Point(0, 0)),
            },
            Interactions = new()
            {
                [new Point(4, 1)] = new Interaction("Room 201. Locked. You can hear a TV playing through the door. Someone's watching the late show."),
                [new Point(14, 1)] = new Interaction("Room 202. Locked. A child's drawing is taped to the door -- a house with a yellow sun."),
                [new Point(24, 1)] = new Interaction("Room 203. Locked. Dead bolted from the inside, by the sound of it."),
                [new Point(4, 8)] = new Interaction("Room 205. Locked. A 'DO NOT DISTURB' sign hangs from the knob. It looks permanent."),
                [new Point(14, 8)] = new Interaction("Room 206. Locked. Something smells like burnt toast."),
                [new Point(24, 8)] = new Interaction("Room 207. Locked. You hear arguing inside -- muffled, tired, old arguments."),
                [new Point(14, 4)] = new Interaction("A bare bulb hangs from the ceiling, casting harsh shadows. One of these shadows could hide anything."),
            }
        };
    }

    // -----
    // Room 9: Apartment 204 - The Bedroom
    // -----
    private static Room CreateApt204()
    {
        string[] map =
        [
            "╔══════════════════════╗",
            "║·░░░░░░··············║",
            "║·░░░░░░··············║",
            "║·░░░░░░··┌────────┐·║",
            "║·········│▒▒▒▒▒▒▒▒│·║",
            "║·········│▒▒▒BED▒▒│·║",
            "║·········│▒▒▒▒▒▒▒▒│·║",
            "║·········└────────┘·║",
            "║·┌────┐··········☼·║",
            "║·│▒▒▒▒│·············║",
            "║·└────┘·············║",
            "║·····················║",
            "╚══════════╡··╞══════╝",
        ];

        var bedText = new Interaction("Vivian Morrow lies still on the bed. She's not sleeping. The bruises on her neck tell a story she'll never finish.");
        var windowText = new Interaction("The window overlooks a fire escape. The curtain moves, but you didn't open the window. Just the draft from the broken latch.");
        var dresserText = new Interaction("A dresser. The drawers are half-open, clothes spilling out. Whoever left wasn't packing for vacation.");
        var lampText = new Interaction("A bedside lamp, knocked on its side. Still plugged in. The bulb is dead.");
        var floorText = new Interaction("Scuff marks on the floor near the door. Could be from shoes -- or from something being dragged.");

        var interactions = new Dictionary<Point, Interaction>();

        // Window -- cols 2-7, rows 1-3
        for (int x = 2; x <= 7; x++)
            for (int y = 1; y <= 3; y++)
                interactions[new Point(x, y)] = windowText;

        // Bed -- cols 11-19, rows 3-7
        for (int x = 11; x <= 19; x++)
            for (int y = 3; y <= 7; y++)
                interactions[new Point(x, y)] = bedText;

        // Dresser -- cols 2-7, rows 8-10
        for (int x = 2; x <= 7; x++)
            for (int y = 8; y <= 10; y++)
                interactions[new Point(x, y)] = dresserText;

        // Lamp -- o at (19, 8)
        interactions[new Point(19, 8)] = lampText;

        // Floor scuffs near door
        interactions[new Point(10, 11)] = floorText;
        interactions[new Point(11, 11)] = floorText;

        return new Room
        {
            Id = "apt_204",
            Name = "APARTMENT 204 - V. SANTOS",
            Description = "The apartment reeks of death. You should leave.",
            Map = NormalizeMap(map),
            PlayerStart = new Point(12, 11),
            Exits = new()
            {
                [new Point(12, 12)] = new RoomExit("apt_hallway", new Point(34, 1), "You step back into the hallway."),
                [new Point(13, 12)] = new RoomExit("apt_hallway", new Point(34, 1)),
            },
            Interactions = interactions,
        };
    }

    // -----
    // Utility
    // -----
    private static string[] NormalizeMap(string[] lines)
    {
        int maxWidth = lines.Max(l => l.Length);
        return lines.Select(l => l.Length < maxWidth ? l + new string(' ', maxWidth - l.Length) : l).ToArray();
    }
}
