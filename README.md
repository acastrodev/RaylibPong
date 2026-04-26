# RAYLIB PONG

A dark arcade-noir Pong built with **Raylib-cs (C# / . NET 8)**.

---

## Build & Run

### Prerequisites

* [. NET 8 SDK](https://dotnet.microsoft.com/download)
* No native libs needed — Raylib-cs bundles its own via NuGet

```bash
cd RaylibPong
dotnet restore
dotnet run
```

### Release build

```bash
dotnet publish -c Release -r win-x64 --self-contained
dotnet publish -c Release -r linux-x64 --self-contained
dotnet publish -c Release -r osx-arm64 --self-contained
```

---

## Controls

### Keyboard

| Key           | Action                     |
|---------------|----------------------------|
| `←` / `→`     | Switch mode on menu        |
| `↑` / `↓`     | Cycle difficulty (1P only) |
| `W` / `S`     | Left paddle                |
| `↑` / `↓`     | Right paddle               |
| `SPACE`       | Serve / Confirm            |
| `P` / `ESC`   | Pause                      |
| `R`           | Return to menu             |
| `ALT + ENTER` | Toggle fullscreen          |

### Gamepad

| Input              | Action                 |
|--------------------|------------------------|
| D-Pad / Left stick | Navigate / move paddle |
| `A` / Cross        | Confirm / Serve        |
| `Start`            | Pause                  |
| `Select`           | Return to menu         |
| **Gamepad 1**      | Left paddle            |
| **Gamepad 2**      | Right paddle (2P)      |

---

## Modes

| Mode          | Description                                       |
|---------------|---------------------------------------------------|
| **1 Player**  | You vs CPU — choose Easy, Medium or Hard          |
| **2 Players** | Local versus on the same keyboard or two gamepads |

---

## AI Difficulty

| Level  | Speed | Reaction | Accuracy | Agression | Error | Feel            |
|--------|-------|----------|----------|-----------|-------|-----------------|
| Easy   | 520   | 0.20s    | 85%      | 0.4       | ±25px | Slow, forgiving |
| Medium | 520   | 0.15s    | 87%      | 0.6       | ±15px | Competitive     |
| Hard   | 520   | 0.08s    | 98%      | 0.8       | ±10px | Near-perfect    |

---

## Features

| Feature              | Detail                                                                                |
|----------------------|---------------------------------------------------------------------------------------|
| **Baal**             | Rotating square with multi-layer neon bloom that expands with rally heat              |
| **Trail**            | 30-sample ghost trail — white at head, fades to ball tint at tail                     |
| **Speed lines**      | Horizontal dashes radiate from Baal above 40% heat                                    |
| **Camera shake**     | Trauma/decay model, intensity scales with rally count                                 |
| **Angle deflection** | Hit position on paddle maps to ±60° exit angle                                        |
| **Paddle spin**      | Moving paddle while hitting transfers Y velocity to ball                              |
| **Paddle glow**      | Multi-layer neon bloom on each paddle                                                 |
| **Centre divider**   | Glowing neon tube effect that intensifies with rally heat                             |
| **Rally system**     | Speed tiers at 5 / 10 / 15 hits                                                       |
| **Multi-ball**       | Spawns after a random threshold (~20 hits), up to 4 simultaneous balls                |
| **Serve countdown**  | Animated 3… 2… 1… before serve is allowed after each point                            |
| **Score pips**       | Row of 7 squares under each score tracking progress                                   |
| **Particles**        | Wall sparks, paddle bursts, score explosions — all square-shaped                      |
| **Banners**          | Slide-up / fade-out tier and multi-ball announcements                                 |
| **Game over**        | Personalised messages per difficulty, animated slide-in                               |
| **Fullscreen**       | ALT+ENTER — renders at 1280×720 scaled to any monitor resolution                      |
| **Sound**            | Procedural audio — wall bounce, paddle hit (pitch rises with heat), score, multi-ball |

---

## Project Structure

```
RaylibPong/
├── RaylibPong.csproj
├── README.md
└── src/
    ├── Program.cs          Window, render texture, fullscreen toggle, game loop
    ├── GameSettings.cs     All constants, enums, DifficultyProfile
    ├── Game.cs             State machine, physics, collision, scoring
    ├── Ball.cs             Baal — physics, trail, glow, speed lines
    ├── Paddle.cs           Paddle with stretch animation and ghost afterimage
    ├── RallyTracker.cs     Hit counter, speed tiers, heat value, ball tint
    ├── ScreenShake.cs      Trauma/decay camera shake
    ├── ParticleEmitter.cs  Fixed-pool square particles
    ├── AiController.cs     Predictive AI with difficulty profiles
    ├── InputReader.cs      Unified keyboard + dual-gamepad input
    ├── HudRenderer.cs      All drawing — menus, HUD, overlays, effects
    └── SoundSystem.cs      Procedural audio, ISoundSystem interface
```

---

## Tuning

Key values in `src/GameSettings.cs` :

```csharp
PointsToWin = 7
BallStartSpeed = 380f
BallMaxSpeed = 900f
ServeDelaySeconds = 3f
MaxSimultaneousBalls = 4
TrailLength = 25
```
