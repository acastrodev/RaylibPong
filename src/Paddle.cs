using Raylib_cs;

namespace RaylibPong.src;

public sealed class Paddle(float positionX, Color bodyColor)
{
    public float PositionX = positionX;
    public float CentreY = GameSettings.ScreenHeight * 0.5f;
    public float CurrentVelocityY;

    private float _stretchTimer;

    private float _ghostCentreY;
    private float _ghostOpacity;

    private readonly Color _bodyColor = bodyColor;

    private const float StretchDuration = 0.15f;
    private const float StretchAmount = 0.18f;
    private const float GhostFadeRate = 3f;

    private static Color Color(int r, int g, int b, int a)
    {
        return new Color((byte)r, (byte)g, (byte)b, (byte)a);
    }

    public Rectangle BoundingRect => new(PositionX, CentreY - GameSettings.PaddleHeight * 0.5f, GameSettings.PaddleWidth, GameSettings.PaddleHeight);

    public void TriggerHitAnimation()
    {
        _stretchTimer = StretchDuration;
        _ghostCentreY = CentreY;
        _ghostOpacity = 0.6f;
    }

    public void Update(float deltaTime)
    {
        if (_stretchTimer > 0f)
        {
            _stretchTimer -= deltaTime;
        }

        if (_ghostOpacity > 0f)
        {
            _ghostOpacity -= GhostFadeRate * deltaTime;
        }

        float halfHeight = GameSettings.PaddleHeight * 0.5f;
        CentreY = Math.Clamp(CentreY, halfHeight, GameSettings.ScreenHeight - halfHeight);
    }

    public void Draw()
    {
        DrawGhostAfterimage();
        DrawBody();
    }

    private void DrawGhostAfterimage()
    {
        if (_ghostOpacity <= 0.01f)
        {
            return;
        }

        int ghostAlpha = (int)(_ghostOpacity * 140);
        var ghostColor = Color(_bodyColor.R, _bodyColor.G, _bodyColor.B, ghostAlpha);

        Raylib.DrawRectangleRec(
            new Rectangle(PositionX, _ghostCentreY - GameSettings.PaddleHeight * 0.5f,
            GameSettings.PaddleWidth,
            GameSettings.PaddleHeight),
            ghostColor);
    }

    private void DrawBody()
    {
        float stretchFraction = _stretchTimer > 0 ? (_stretchTimer / StretchDuration) * StretchAmount : 0f;
        float drawWidth = GameSettings.PaddleWidth * (1f - stretchFraction);
        float drawHeight = GameSettings.PaddleHeight * (1f + stretchFraction * 0.5f);
        float drawX = PositionX + (GameSettings.PaddleWidth - drawWidth) * 0.5f;
        float drawY = CentreY - drawHeight * 0.5f;

        Span<(float expand, int alpha)> glowLayers =
        [
            (44f, 5),
            (30f, 9),
            (20f, 15),
            (13f, 24),
            (8f, 36),
            (4f, 55),
            (2f, 80),
        ];

        foreach (var (expand, alpha) in glowLayers)
        {
            float whiteness = alpha / 110f;
            int r = (int)Math.Min(255, _bodyColor.R + (255 - _bodyColor.R) * whiteness * 0.4f);
            int g = (int)Math.Min(255, _bodyColor.G + (255 - _bodyColor.G) * whiteness * 0.2f);
            int b = (int)Math.Min(255, _bodyColor.B + (255 - _bodyColor.B) * whiteness * 0.1f);

            Raylib.DrawRectangle(
                (int)(drawX - expand * 0.5f),
                (int)(drawY - expand * 0.25f),
                (int)(drawWidth + expand),
                (int)(drawHeight + expand * 0.5f),
                Color(r, g, b, alpha));
        }

        Raylib.DrawRectangle((int)drawX, (int)drawY, (int)drawWidth, (int)drawHeight, _bodyColor);

        float edgeWidth = Math.Max(2f, drawWidth * 0.28f);
        float edgeHeight = drawHeight * 0.7f;
        float edgeX = drawX + (drawWidth - edgeWidth) * 0.5f;
        float edgeY = drawY + (drawHeight - edgeHeight) * 0.5f;

        Raylib.DrawRectangle((int)edgeX, (int)edgeY, (int)edgeWidth, (int)edgeHeight, Color(255, 255, 255, 90));
        Raylib.DrawRectangle((int)drawX, (int)drawY, (int)drawWidth, 2, Color(255, 255, 255, 70));
        Raylib.DrawRectangle((int)drawX, (int)(drawY + drawHeight - 2), (int)drawWidth, 2, Color(255, 255, 255, 50));
    }
}
