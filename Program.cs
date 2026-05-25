using System.Runtime.InteropServices;
using SadConsole;
using SadConsole.Configuration;
using AsciiGumshoe;

Settings.WindowTitle = "ASCII GUMSHOE";

Builder config = new Builder()
    .SetWindowSizeInCells(100, 38)
    .SetStartingScreen<GameScreen>()
    .ConfigureFonts(useExtendedDefault: true)
    ;

Game.Create(config);

// Set window icon via SDL2 (MonoGame DesktopGL uses SDL2 internally)
try
{
    var bmpPath = Path.Combine(AppContext.BaseDirectory, "Icon.bmp");
    if (File.Exists(bmpPath))
    {
        // SadConsole v10: GameHost.Instance is the host, get MonoGame window via reflection
        var host = GameHost.Instance;
        var mgProp = host.GetType().GetProperty("MonoGameInstance");
        if (mgProp != null)
        {
            dynamic monoGame = mgProp.GetValue(host)!;
            var monoGameWindow = monoGame.Window;
            var handleProp = ((object)monoGameWindow).GetType().GetProperty("Handle",
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic
                | System.Reflection.BindingFlags.Instance);
            if (handleProp != null)
            {
                var sdlWindow = (IntPtr)handleProp.GetValue(monoGameWindow)!;
                var surface = SDL_LoadBMP(bmpPath);
                if (surface != IntPtr.Zero)
                {
                    SDL_SetWindowIcon(sdlWindow, surface);
                    SDL_FreeSurface(surface);
                }
            }
        }
    }
}
catch
{
    // Icon is optional
}

Game.Instance.Run();
Game.Instance.Dispose();

// SDL2 P/Invoke - MonoGame DesktopGL already loads SDL2
[DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)]
static extern IntPtr SDL_LoadBMP_RW(IntPtr src, int freesrc);

[DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)]
static extern IntPtr SDL_RWFromFile([MarshalAs(UnmanagedType.LPUTF8Str)] string file,
    [MarshalAs(UnmanagedType.LPUTF8Str)] string mode);

[DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)]
static extern void SDL_SetWindowIcon(IntPtr window, IntPtr icon);

[DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)]
static extern void SDL_FreeSurface(IntPtr surface);

static IntPtr SDL_LoadBMP(string file)
{
    var rw = SDL_RWFromFile(file, "rb");
    return rw == IntPtr.Zero ? IntPtr.Zero : SDL_LoadBMP_RW(rw, 1);
}
