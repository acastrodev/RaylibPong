using Raylib_cs;
using System.Numerics;

namespace RaylibPong.src;

public sealed class Ball
{
    public Vector2 Position;
    public Vector2 Velocity;
    public float RotationDegrees;
    public bool IsActive = true;
    public ScoredSide ScoredSide = ScoredSide.None;

    private readonly Vector2[] _trailPositions = new Vector2[GameSettings.TrailLength];
    private readonly float[] _trailRotations = new float[GameSettings.TrailLength];
    private int _trailWriteHead;
    private int _trailSampleCount;

    private static Color Color(int r, int g, int b, int a) => new((byte)r, (byte)g, (byte)b, (byte)a);

    public Ball(Vector2 startPosition, Vector2 startVelocity)
    {
        Position = startPosition;
        Velocity = startVelocity;
        Array.Fill(_trailPositions, startPosition);
    }

    public void Update(float deltaTime)
    {
        RecordTrailSample();
        Position += Velocity * deltaTime;
        float speed = Velocity.Length();
        float rotationRate = 180f + speed * 0.01f;
        RotationDegrees += rotationRate * deltaTime;
    }

    public void ClampToMaxSpeed(float maxSpeed)
    {
        float currentSpeed = Velocity.Length();
        if (currentSpeed > maxSpeed)
            Velocity = Vector2.Normalize(Velocity) * maxSpeed;
    }

    private void RecordTrailSample()
    {
        _trailPositions[_trailWriteHead] = Position;
        _trailRotations[_trailWriteHead] = RotationDegrees;
        _trailWriteHead = (_trailWriteHead + 1) % GameSettings.TrailLength;
        if (_trailSampleCount < GameSettings.TrailLength)
            _trailSampleCount++;
    }

    public void Draw(Color tintColor, float rallyHeat)
    {
        DrawGlowLayers(tintColor, rallyHeat);
        DrawTrail(tintColor);
        DrawSpeedLines(tintColor, rallyHeat);
        DrawCore(tintColor);
    }

    private void DrawTrail(Color tintColor)
    {
        int trailCount = _trailSampleCount - 1;
        if (trailCount <= 0) return;

        for (int i = 0; i < trailCount; i++)
        {
            int sampleIndex = ((_trailWriteHead - 1 - i) + GameSettings.TrailLength) % GameSettings.TrailLength;
            float ageFraction = 1f - (float)(i + 1) / _trailSampleCount;
            float trailSize = GameSettings.BallSize * ageFraction * 0.85f;
            int alpha = (int)(200 * ageFraction * ageFraction);

            // i=0 is newest (closest to ball) -> colorT=1 -> tintColor
            // i=trailCount-1 is oldest (tail)  -> colorT=0 -> white
            float colorT = 1f - (float)i / trailCount;
            int r = (int)(255 + (tintColor.R - 255) * colorT);
            int g = (int)(255 + (tintColor.G - 255) * colorT);
            int b = (int)(255 + (tintColor.B - 255) * colorT);

            Raylib.DrawRectanglePro(
                new Rectangle(_trailPositions[sampleIndex].X, _trailPositions[sampleIndex].Y, trailSize, trailSize),
                new Vector2(trailSize * 0.5f, trailSize * 0.5f),
                _trailRotations[sampleIndex],
                Color(Math.Clamp(r, 0, 255), Math.Clamp(g, 0, 255), Math.Clamp(b, 0, 255), alpha));
        }
    }

    private void DrawSpeedLines(Color tintColor, float rallyHeat)
    {
        const float HeatThreshold = 0.4f;
        const float MaxLinesAtFullHeat = 6f;
        const float MinLineLength = 12f;
        const float MaxLineLength = 40f;
        const float MaxSpreadY = 2.5f;
        const float MaxOffsetX = 1.5f;

        if (rallyHeat <= HeatThreshold) return;

        int lineCount = (int)(rallyHeat * MaxLinesAtFullHeat);
        for (int i = 0; i < lineCount; i++)
        {
            float ySpread = (Random.Shared.NextSingle() - 0.5f) * GameSettings.BallSize * MaxSpreadY;
            float xOffset = Random.Shared.NextSingle() * GameSettings.BallSize * MaxOffsetX;
            float lineLength = MinLineLength + Random.Shared.NextSingle() * (MaxLineLength - MinLineLength);
            float directionX = -MathF.Sign(Velocity.X);
            var lineStart = new Vector2(Position.X + directionX * xOffset, Position.Y + ySpread);
            var lineEnd = new Vector2(lineStart.X + directionX * lineLength, lineStart.Y);
            int lineAlpha = (int)(120 * rallyHeat);
            Raylib.DrawLineEx(lineStart, lineEnd, 1.5f, Color(tintColor.R, tintColor.G, tintColor.B, lineAlpha));
        }
    }

    private void DrawGlowLayers(Color tintColor, float rallyHeat)
    {
        float baseSize  = GameSettings.BallSize;
        float heatBoost = rallyHeat * 8f;

        // Outer layers use tintColor; inner layers (coreProximity->1) shift slightly toward white-hot
        Span<(float padding, int alpha)> layers =
        [
            (28f + heatBoost, 5),
            (20f + heatBoost, 10),
            (13f + heatBoost, 18),
            ( 8f + heatBoost, 30),
            ( 5f,             52),
            ( 3f,             80),
            ( 1.5f,          120),
        ];

        int layerCount = layers.Length;
        for (int i = 0; i < layerCount; i++)
        {
            var (padding, alpha) = layers[i];
            float layerSize = baseSize + padding;
            float coreProximity = (float)i / (layerCount - 1);
            int r = (int)(tintColor.R + (255 - tintColor.R) * coreProximity * 0.5f);
            int g = (int)(tintColor.G + (255 - tintColor.G) * coreProximity * 0.3f);
            int b = (int)(tintColor.B + (255 - tintColor.B) * coreProximity * 0.15f);

            Raylib.DrawRectanglePro(
                new Rectangle(Position.X, Position.Y, layerSize, layerSize),
                new Vector2(layerSize * 0.5f, layerSize * 0.5f),
                RotationDegrees,
                new Color((byte)Math.Min(255, r), (byte)Math.Min(255, g), (byte)Math.Min(255, b), (byte)alpha));
        }
    }

    private void DrawCore(Color tintColor)
    {
        float size = GameSettings.BallSize;
        Raylib.DrawRectanglePro(
            new Rectangle(Position.X, Position.Y, size, size),
            new Vector2(size * 0.5f, size * 0.5f),
            RotationDegrees, tintColor);
    }
}
