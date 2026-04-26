using Raylib_cs;

namespace RaylibPong.src;

public static class InputReader
{
    private const int Gamepad1Index = 0;
    private const int Gamepad2Index = 1;
    private const float StickDeadzone = 0.15f;

    public static float Player1VerticalAxis()
    {
        float axis = 0f;

        if (Raylib.IsKeyDown(KeyboardKey.W)) axis -= 1f;
        if (Raylib.IsKeyDown(KeyboardKey.S)) axis += 1f;

        if (Raylib.IsGamepadAvailable(Gamepad1Index))
        {
            float stick = Raylib.GetGamepadAxisMovement(Gamepad1Index, GamepadAxis.LeftY);

            if (MathF.Abs(stick) > StickDeadzone)
            {
                axis += stick;
            }
            if (Raylib.IsGamepadButtonDown(Gamepad1Index, GamepadButton.LeftFaceUp))
            {
                axis -= 1f;
            }
            if (Raylib.IsGamepadButtonDown(Gamepad1Index, GamepadButton.LeftFaceDown))
            {
                axis += 1f;
            }
        }

        return Math.Clamp(axis, -1f, 1f);
    }

    public static float Player2VerticalAxis()
    {
        float axis = 0f;

        if (Raylib.IsKeyDown(KeyboardKey.Up))
        {
            axis -= 1f;
        }

        if (Raylib.IsKeyDown(KeyboardKey.Down))
        {
            axis += 1f;
        }

        if (Raylib.IsGamepadAvailable(Gamepad2Index))
        {
            float stick = Raylib.GetGamepadAxisMovement(Gamepad2Index, GamepadAxis.LeftY);

            if (MathF.Abs(stick) > StickDeadzone)
            {
                axis += stick;
            }

            if (Raylib.IsGamepadButtonDown(Gamepad2Index, GamepadButton.LeftFaceUp))
            {
                axis -= 1f;
            }

            if (Raylib.IsGamepadButtonDown(Gamepad2Index, GamepadButton.LeftFaceDown))
            {
                axis += 1f;
            }
        }

        return Math.Clamp(axis, -1f, 1f);
    }


    public static bool ServePressed()
    {
        return Raylib.IsKeyPressed(KeyboardKey.Space) || Raylib.IsKeyPressed(KeyboardKey.Enter) || AnyGamepadPressed(GamepadButton.RightFaceDown);
    }

    public static bool PausePressed()
    {
        return Raylib.IsKeyPressed(KeyboardKey.Escape) || Raylib.IsKeyPressed(KeyboardKey.P) || AnyGamepadPressed(GamepadButton.MiddleRight);
    }

    public static bool ReturnToMenuPressed()
    {
        return Raylib.IsKeyPressed(KeyboardKey.R) || AnyGamepadPressed(GamepadButton.MiddleLeft);
    }

    public static bool MenuLeftPressed()
    {
        return Raylib.IsKeyPressed(KeyboardKey.Left) || Raylib.IsKeyPressed(KeyboardKey.A) || GamepadPressed(Gamepad1Index, GamepadButton.LeftFaceLeft);
    }

    public static bool MenuRightPressed()
    {
        return Raylib.IsKeyPressed(KeyboardKey.Right) || Raylib.IsKeyPressed(KeyboardKey.D) || GamepadPressed(Gamepad1Index, GamepadButton.LeftFaceRight);
    }

    public static bool MenuUpPressed()
    {
        return Raylib.IsKeyPressed(KeyboardKey.Up) || Raylib.IsKeyPressed(KeyboardKey.W) || GamepadPressed(Gamepad1Index, GamepadButton.LeftFaceUp);
    }

    public static bool MenuDownPressed()
    {
        return Raylib.IsKeyPressed(KeyboardKey.Down) || Raylib.IsKeyPressed(KeyboardKey.S) || GamepadPressed(Gamepad1Index, GamepadButton.LeftFaceDown);
    }

    public static bool IsGamepad1Connected()
    {
        return Raylib.IsGamepadAvailable(Gamepad1Index);
    }

    public static bool IsGamepad2Connected()
    {
        return Raylib.IsGamepadAvailable(Gamepad2Index);
    }

    private static bool AnyGamepadPressed(GamepadButton button)
    {
        return GamepadPressed(Gamepad1Index, button) || GamepadPressed(Gamepad2Index, button);
    }

    private static bool GamepadPressed(int gamepadIndex, GamepadButton button)
    {
        return Raylib.IsGamepadAvailable(gamepadIndex) && Raylib.IsGamepadButtonPressed(gamepadIndex, button);
    }
}
