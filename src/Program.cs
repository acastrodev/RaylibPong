using Raylib_cs;
using RaylibPong.src;
using System.Numerics;

Raylib.SetConfigFlags(ConfigFlags.FullscreenMode);
Raylib.InitWindow(GameSettings.ScreenWidth, GameSettings.ScreenHeight, GameSettings.WindowTitle);

int monitor = Raylib.GetCurrentMonitor();
Raylib.SetWindowSize(Raylib.GetMonitorWidth(monitor), Raylib.GetMonitorHeight(monitor));

Raylib.SetTargetFPS(GameSettings.TargetFps);
Raylib.SetExitKey(KeyboardKey.Null);

RenderTexture2D target = Raylib.LoadRenderTexture(GameSettings.ScreenWidth, GameSettings.ScreenHeight);
Raylib.SetTextureFilter(target.Texture, TextureFilter.Point);

ISoundSystem soundSystem;
try
{
    soundSystem = new SoundSystem();
}
catch
{
    soundSystem = new NullSoundSystem();
}

using var game = new Game(soundSystem);

while (!Raylib.WindowShouldClose())
{
    bool altHeld = Raylib.IsKeyDown(KeyboardKey.LeftAlt) || Raylib.IsKeyDown(KeyboardKey.RightAlt);

    if (altHeld && Raylib.IsKeyPressed(KeyboardKey.Enter))
    {
        if (Raylib.IsWindowFullscreen())
        {
            Raylib.ToggleFullscreen();
            Raylib.SetWindowSize(GameSettings.ScreenWidth, GameSettings.ScreenHeight);
        }
        else
        {
            int m = Raylib.GetCurrentMonitor();
            Raylib.SetWindowSize(Raylib.GetMonitorWidth(m), Raylib.GetMonitorHeight(m));
            Raylib.ToggleFullscreen();
        }
    }

    game.Update();

    float sw = Raylib.GetScreenWidth();
    float sh = Raylib.GetScreenHeight();
    float scale = Math.Min(sw / GameSettings.ScreenWidth, sh / GameSettings.ScreenHeight);

    Raylib.BeginTextureMode(target);
    Raylib.ClearBackground(Color.Black);
    game.Draw();
    Raylib.EndTextureMode();

    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);
    Raylib.DrawTexturePro(
        target.Texture,
        new Rectangle(0, 0, target.Texture.Width, -target.Texture.Height),
        new Rectangle(
            (sw - GameSettings.ScreenWidth  * scale) * 0.5f,
            (sh - GameSettings.ScreenHeight * scale) * 0.5f,
            GameSettings.ScreenWidth  * scale,
            GameSettings.ScreenHeight * scale),
        Vector2.Zero, 0f, Color.White);
    Raylib.EndDrawing();
}

Raylib.UnloadRenderTexture(target);
Raylib.CloseWindow();
