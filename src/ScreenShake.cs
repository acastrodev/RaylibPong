using Raylib_cs;
using System.Numerics;

namespace RaylibPong.src;

public sealed class ScreenShake
{
    private float _traumaLevel;
    private float _noiseTime;

    public Vector2 CurrentOffset { get; private set; }

    public void AddTrauma(float traumaAmount) =>
        _traumaLevel = Math.Min(1f, _traumaLevel + traumaAmount);

    public void Update(float deltaTime)
    {
        _traumaLevel = Math.Max(0f, _traumaLevel - GameSettings.ShakeDecayRate * deltaTime);

        float shakeIntensity = _traumaLevel * _traumaLevel;

        if (shakeIntensity < 0.001f)
        {
            CurrentOffset = Vector2.Zero;
            return;
        }

        _noiseTime += deltaTime * 60f;
        float offsetX = MathF.Sin(_noiseTime * 1.3f + 0.7f) * shakeIntensity * GameSettings.ShakeMaxOffset;
        float offsetY = MathF.Sin(_noiseTime * 0.9f + 2.1f) * shakeIntensity * GameSettings.ShakeMaxOffset;
        CurrentOffset = new Vector2(offsetX, offsetY);
    }

    public Camera2D ToCamera2D() => new()
    {
        Offset = CurrentOffset,
        Target = Vector2.Zero,
        Rotation = 0f,
        Zoom = 1f
    };
}
