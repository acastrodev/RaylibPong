using Raylib_cs;
using System.Numerics;

namespace RaylibPong.src;

public sealed class HudRenderer
{
    private float _leftSideFlash;
    private float _rightSideFlash;
    private float _vignetteStrength;
    private float _leftScoreScaleTimer;
    private float _rightScoreScaleTimer;

    private float _bannerRemainingTime;
    private float _bannerTotalTime;
    private string _bannerText = string.Empty;

    private const float FlashDecayRate = 3.0f;
    private const float VignetteDecayRate = 2.5f;
    private const float ScoreScaleDecayRate = 1.0f;
    private const float BannerFadeInSpeed = 8.0f;
    private const float BannerFadeOutThreshold = 0.3f;
    private const float BannerSlideDistance = 18f;
    private const float BannerDefaultDuration = 1.8f;
    private const float CountdownFontSizeBase = 80f;
    private const float CountdownScaleBoost = 0.6f;

    private static Color Color(int r, int g, int b, int a) => new((byte)r, (byte)g, (byte)b, (byte)a);
    public void FlashLeftSide() { _leftSideFlash = 1f; _leftScoreScaleTimer = 0.45f; }
    public void FlashRightSide() { _rightSideFlash = 1f; _rightScoreScaleTimer = 0.45f; }
    public void PulseVignette(float amount) => _vignetteStrength = Math.Min(1f, _vignetteStrength + amount);

    public void ShowBanner(string text)
    {
        _bannerText = text;
        _bannerRemainingTime = BannerDefaultDuration;
        _bannerTotalTime = BannerDefaultDuration;
    }

    public void Update(float deltaTime)
    {
        _leftSideFlash = Math.Max(0f, _leftSideFlash - FlashDecayRate * deltaTime);
        _rightSideFlash = Math.Max(0f, _rightSideFlash - FlashDecayRate * deltaTime);
        _vignetteStrength = Math.Max(0f, _vignetteStrength - VignetteDecayRate * deltaTime);
        _leftScoreScaleTimer = Math.Max(0f, _leftScoreScaleTimer - ScoreScaleDecayRate * deltaTime);
        _rightScoreScaleTimer = Math.Max(0f, _rightScoreScaleTimer - ScoreScaleDecayRate * deltaTime);
    }

    public static void DrawBackground(float rallyHeat)
    {
        Raylib.ClearBackground(Color(8, 8, 12, 255));

        int centreX = GameSettings.ScreenWidth / 2;

        Span<(int halfWidth, int baseAlpha)> haloLayers =
        [
            (22, 2),
            (14, 4),
            (8, 8),
            (4, 14),
            (2, 22),
        ];

        foreach (var (halfWidth, baseAlpha) in haloLayers)
        {
            int layerAlpha = (int)(baseAlpha * (0.6f + rallyHeat * 0.4f));
            Raylib.DrawRectangle(centreX - halfWidth, 0, halfWidth * 2, GameSettings.ScreenHeight, Color(255, 255, 255, layerAlpha));
        }

        const int DashCount = 20;
        float dashHeight = GameSettings.ScreenHeight / (DashCount * 2f);

        for (int i = 0; i < DashCount; i++)
        {
            float y = i * dashHeight * 2f;
            int dashAlpha = (int)(120 + rallyHeat * 80);
            Raylib.DrawRectangle(centreX - 1, (int)y, 2, (int)dashHeight, Color(255, 255, 255, dashAlpha));
        }

        const int ScanlineSpacing = 4;

        for (int y = 0; y < GameSettings.ScreenHeight; y += ScanlineSpacing)
        {
            Raylib.DrawRectangle(0, y, GameSettings.ScreenWidth, 1, Color(0, 0, 0, 28));
        }
    }

    public void DrawVignette(float rallyHeat)
    {
        const int EdgeVignetteWidth = 80;
        const int EdgeVignetteHeight = 55;

        if (_leftSideFlash > 0.01f)
        {
            Raylib.DrawRectangle(0, 0, GameSettings.ScreenWidth / 2, GameSettings.ScreenHeight, Color(255, 80, 20, (int)(_leftSideFlash * 55)));
        }

        if (_rightSideFlash > 0.01f)
        {
            Raylib.DrawRectangle(GameSettings.ScreenWidth / 2, 0, GameSettings.ScreenWidth / 2, GameSettings.ScreenHeight, Color(255, 80, 20, (int)(_rightSideFlash * 55)));
        }

        if (_vignetteStrength > 0.01f || rallyHeat > 0.3f)
        {
            int intensity = (int)((_vignetteStrength * 0.5f + rallyHeat * 0.25f) * 80);
            Raylib.DrawRectangle(0, 0, EdgeVignetteWidth, GameSettings.ScreenHeight, Color(180, 30, 10, intensity / 2));
            Raylib.DrawRectangle(GameSettings.ScreenWidth - EdgeVignetteWidth, 0, EdgeVignetteWidth, GameSettings.ScreenHeight, Color(180, 30, 10, intensity / 2));
            Raylib.DrawRectangle(0, 0, GameSettings.ScreenWidth, EdgeVignetteHeight, Color(180, 30, 10, intensity / 3));
            Raylib.DrawRectangle(0, GameSettings.ScreenHeight - EdgeVignetteHeight, GameSettings.ScreenWidth, EdgeVignetteHeight, Color(180, 30, 10, intensity / 3));
        }
    }

    public void DrawHud(int leftScore, int rightScore, int rallyHits, GameMode mode, AiDifficulty difficulty, bool gamepad1Connected, bool gamepad2Connected)
    {
        float leftScale = _leftScoreScaleTimer > 0 ? 1f + _leftScoreScaleTimer * 0.8f : 1f;
        float rightScale = _rightScoreScaleTimer > 0 ? 1f + _rightScoreScaleTimer * 0.8f : 1f;

        DrawScoreNumber(leftScore, GameSettings.ScreenWidth / 4, 22, leftScale, Color(255, 255, 255, 200));
        DrawScoreNumber(rightScore, GameSettings.ScreenWidth * 3 / 4, 22, rightScale, Color(255, 255, 255, 200));

        DrawScorePips(leftScore, GameSettings.ScreenWidth / 4, 102, Color(80, 180, 255, 180));
        DrawScorePips(rightScore, GameSettings.ScreenWidth * 3 / 4, 102, Color(255, 100, 80, 180));

        DrawPlayerLabels(mode, difficulty, gamepad1Connected, gamepad2Connected);

        if (rallyHits > 0)
        {
            string rallyText = $"RALLY  {rallyHits}";
            int textWidth = Raylib.MeasureText(rallyText, 20);
            int textAlpha = Math.Min(255, 140 + rallyHits * 6);

            Raylib.DrawText(rallyText, GameSettings.ScreenWidth / 2 - textWidth / 2, 26, 20, Color(255, 200, 80, textAlpha));
        }

        Raylib.DrawText("[P] Pause   [R] Menu", 8, GameSettings.ScreenHeight - 20, 13, Color(255, 255, 255, 40));
    }

    private static void DrawScoreNumber(int score, int centreX, int y, float scale, Color color)
    {
        string text = score.ToString();
        int fontSize = (int)(GameSettings.ScoreNumberFontSize * scale);
        int textWidth = Raylib.MeasureText(text, fontSize);
        Raylib.DrawText(text, centreX - textWidth / 2, y, fontSize, color);
    }

    private static void DrawScorePips(int score, int centreX, int y, Color litColor)
    {
        int totalPips = GameSettings.PointsToWin;
        int totalWidth = totalPips * GameSettings.PipSize + (totalPips - 1) * GameSettings.PipGap;
        int startX = centreX - totalWidth / 2;

        for (int i = 0; i < totalPips; i++)
        {
            int pipX = startX + i * (GameSettings.PipSize + GameSettings.PipGap);
            bool isLit = i < score;
            Color pipColor = isLit ? litColor : Color(litColor.R / 4, litColor.G / 4, litColor.B / 4, 80);

            Raylib.DrawRectangle(pipX, y, GameSettings.PipSize, GameSettings.PipSize, pipColor);
            if (isLit)
            {
                Raylib.DrawRectangleLines(pipX - 1, y - 1, GameSettings.PipSize + 2, GameSettings.PipSize + 2, new Color(litColor.R, litColor.G, litColor.B, (byte)100));
            }
        }
    }

    private static void DrawPlayerLabels(GameMode mode, AiDifficulty difficulty, bool gp1, bool gp2)
    {
        const int LabelFontSize = 14;
        const int LabelY = 6;

        string leftLabel = gp1 ? "P1 [GP1]" : "P1 [W/S]";
        string rightLabel = mode == GameMode.OnePlayer ? $"CPU  [{DifficultyProfile.For(difficulty).Label}]" : (gp2 ? "P2 [GP2]" : "P2 [UP/DN]");

        Color rightLabelColor;

        if (mode == GameMode.OnePlayer)
        {
            rightLabelColor = difficulty switch
            {
                AiDifficulty.Easy => Color(80, 220, 120, 160),
                AiDifficulty.Hard => Color(255, 80, 60, 160),
                AiDifficulty.Medium => Color(255, 200, 60, 160),
                _ => Color(255, 200, 60, 160)
            };
        }
        else
        {
            rightLabelColor = Color(255, 100, 80, 160);
        }

        Raylib.DrawText(leftLabel, 10, LabelY, LabelFontSize, Color(80, 180, 255, 160));
        int rightLabelWidth = Raylib.MeasureText(rightLabel, LabelFontSize);
        Raylib.DrawText(rightLabel, GameSettings.ScreenWidth - rightLabelWidth - 10, LabelY, LabelFontSize, rightLabelColor);
    }

    public static void DrawServeHint(float screenTime, float countdown)
    {
        if (countdown > 0f)
        {
            int countdownNumber = (int)MathF.Ceiling(countdown);
            float secondFraction = countdown - MathF.Floor(countdown);
            float ageFraction = secondFraction < 0.001f ? 1f : secondFraction;
            float displayScale = 1f + ageFraction * CountdownScaleBoost;
            int fontSize = (int)(CountdownFontSizeBase * displayScale);
            string numberText = countdownNumber.ToString();
            int textWidth = Raylib.MeasureText(numberText, fontSize);
            int textAlpha = Math.Clamp((int)(ageFraction * 255), 40, 255);

            Raylib.DrawText(
                numberText,
                GameSettings.ScreenWidth / 2 - textWidth / 2,
                GameSettings.ScreenHeight / 2 - fontSize / 2 + 60,
                fontSize, Color(255, 200, 80, textAlpha));
        }
        else
        {
            const string HintText = "PRESS  SPACE / A  TO SERVE";
            const int HintFontSize = 22;
            float blink = MathF.Sin(screenTime * 4f) * 0.5f + 0.5f;
            int hintWidth = Raylib.MeasureText(HintText, HintFontSize);

            Raylib.DrawText(HintText,
                GameSettings.ScreenWidth / 2 - hintWidth / 2,
                GameSettings.ScreenHeight - 52,
                HintFontSize, Color(255, 200, 80, (int)(80 + blink * 170)));
        }
    }

    public void DrawBanner(float deltaTime)
    {
        if (_bannerRemainingTime <= 0f) return;
        _bannerRemainingTime -= deltaTime;

        float lifeFraction = _bannerRemainingTime / _bannerTotalTime;
        float fadeIn = Math.Min(1f, (_bannerTotalTime - _bannerRemainingTime) * BannerFadeInSpeed);
        float fadeOut = lifeFraction < BannerFadeOutThreshold
                             ? lifeFraction / BannerFadeOutThreshold : 1f;
        float totalAlpha = fadeIn * fadeOut;
        float slideOffsetY = (1f - fadeOut) * -BannerSlideDistance;

        const int BannerFontSize = 34;
        int textWidth = Raylib.MeasureText(_bannerText, BannerFontSize);
        int textX = GameSettings.ScreenWidth / 2 - textWidth / 2;
        int textY = (int)(GameSettings.ScreenHeight / 2 - 28 + slideOffsetY);

        Raylib.DrawText(_bannerText, textX + 2, textY + 2, BannerFontSize, Color(0, 0, 0, (int)(totalAlpha * 160)));
        Raylib.DrawText(_bannerText, textX, textY, BannerFontSize, Color(255, 200, 60, (int)(totalAlpha * 230)));
    }

    public void DrawPauseOverlay()
    {
        const int OverlayAlpha = 130;
        const int TitleFontSize = 64;
        const int SubtitleFontSize = 20;

        Raylib.DrawRectangle(0, 0, GameSettings.ScreenWidth, GameSettings.ScreenHeight, Color(0, 0, 0, OverlayAlpha));

        string pauseText = "PAUSED";
        int titleWidth = Raylib.MeasureText(pauseText, TitleFontSize);
        Raylib.DrawText(pauseText, GameSettings.ScreenWidth / 2 - titleWidth / 2, GameSettings.ScreenHeight / 2 - 44, TitleFontSize, Raylib_cs.Color.White);

        string resumeText = "SPACE / P  to resume        R  to return to menu";
        int resumeWidth = Raylib.MeasureText(resumeText, SubtitleFontSize);
        Raylib.DrawText(resumeText, GameSettings.ScreenWidth / 2 - resumeWidth / 2, GameSettings.ScreenHeight / 2 + 28, SubtitleFontSize, Color(200, 200, 200, 200));
    }

    public void DrawGameOverOverlay(int leftScore, int rightScore, float screenTime, GameMode mode, AiDifficulty difficulty)
    {
        const float AnimStartDelay = 0.35f;
        const float OverlayFadeInSpeed = 340f;
        const float PromptAppearAfter = 1.2f;
        const int WinnerFontSize = 72;
        const int ScoreFontSize = 46;
        const int SubtextFontSize = 18;
        const int PromptFontSize = 22;

        int overlayAlpha = (int)Math.Min(170, screenTime * OverlayFadeInSpeed);
        Raylib.DrawRectangle(0, 0, GameSettings.ScreenWidth, GameSettings.ScreenHeight, Color(0, 0, 0, overlayAlpha));

        if (screenTime < AnimStartDelay) return;

        bool leftWon = leftScore > rightScore;
        float entryT = Math.Min(1f, (screenTime - AnimStartDelay) * 3f);
        float easedEntry = 1f - MathF.Pow(1f - entryT, 3f);
        int winnerY = (int)(GameSettings.ScreenHeight / 2 - 64 - 80 * (1f - easedEntry));
        int fadeAlpha = (int)(245 * easedEntry);

        string winnerText = BuildWinnerText(leftWon, mode);
        int winnerWidth = Raylib.MeasureText(winnerText, WinnerFontSize);
        Raylib.DrawText(winnerText, GameSettings.ScreenWidth / 2 - winnerWidth / 2, winnerY, WinnerFontSize, Color(255, 200, 60, fadeAlpha));

        string scoreText = $"{leftScore}  :  {rightScore}";
        int scoreWidth = Raylib.MeasureText(scoreText, ScoreFontSize);
        Raylib.DrawText(scoreText, GameSettings.ScreenWidth / 2 - scoreWidth / 2, GameSettings.ScreenHeight / 2 + 20, ScoreFontSize, Color(255, 255, 255, (int)(220 * easedEntry)));

        int pipRowY = GameSettings.ScreenHeight / 2 + 80;
        DrawScorePips(leftScore, GameSettings.ScreenWidth / 4, pipRowY, Color(80, 180, 255, (int)(180 * easedEntry)));
        DrawScorePips(rightScore, GameSettings.ScreenWidth * 3 / 4, pipRowY, Color(255, 100, 80, (int)(180 * easedEntry)));

        if (mode == GameMode.OnePlayer)
        {
            string callout = BuildCalloutText(leftWon, difficulty);
            int calloutWidth = Raylib.MeasureText(callout, SubtextFontSize);
            Color calloutColor = leftWon
                ? Color(150, 220, 130, (int)Math.Min(200, (screenTime - AnimStartDelay) * 400))
                : Color(200, 160, 100, (int)Math.Min(200, (screenTime - AnimStartDelay) * 400));
            Raylib.DrawText(callout, GameSettings.ScreenWidth / 2 - calloutWidth / 2, GameSettings.ScreenHeight / 2 - 100, SubtextFontSize, calloutColor);
        }

        if (screenTime > PromptAppearAfter)
        {
            const string PromptText = "SPACE / A  to return to menu";
            float blink = MathF.Sin(screenTime * 4f) * 0.5f + 0.5f;
            int promptWidth = Raylib.MeasureText(PromptText, PromptFontSize);
            Raylib.DrawText(PromptText, GameSettings.ScreenWidth / 2 - promptWidth / 2, GameSettings.ScreenHeight / 2 + 112, PromptFontSize, Color(255, 200, 80, (int)(80 + blink * 175)));
        }
    }

    private static string BuildWinnerText(bool leftWon, GameMode mode) =>
        mode == GameMode.OnePlayer
            ? (leftWon ? "YOU  WIN!" : "CPU  WINS!")
            : (leftWon ? "LEFT  WINS!" : "RIGHT  WINS!");

    private static string BuildCalloutText(bool playerWon, AiDifficulty difficulty)
    {
        if (playerWon)
        {
            return difficulty switch
            {
                AiDifficulty.Hard => "Flawless. HARD mode conquered.",
                AiDifficulty.Easy => "Warmed up? Try MEDIUM next.",
                _ => "Nicely done — step up to HARD?"
            };
        }
        else
        {
            return difficulty switch
            {
                AiDifficulty.Easy => "Even on EASY... try again!",
                AiDifficulty.Hard => "Beaten on HARD — respect.",
                _ => "The CPU was too good today."
            };
        }
    }

    public void DrawModeSelectScreen(float time, GameMode selectedMode, AiDifficulty difficulty)
    {
        Raylib.ClearBackground(Color(8, 8, 12, 255));

        DrawModeSelectTitle(time);

        const int BoxWidth = 310;
        const int BoxHeight = 260;
        const int BoxGap = 32;
        int totalBoxWidth = BoxWidth * 2 + BoxGap;
        int box1X = GameSettings.ScreenWidth / 2 - totalBoxWidth / 2;
        int box2X = box1X + BoxWidth + BoxGap;
        const int BoxY = GameSettings.ScreenHeight / 2 - BoxHeight / 2;

        DrawOnePlayerBox(time, box1X, BoxY, BoxWidth, BoxHeight, selectedMode == GameMode.OnePlayer, difficulty);
        DrawTwoPlayersBox(time, box2X, BoxY, BoxWidth, BoxHeight, selectedMode == GameMode.TwoPlayer);
        DrawModeSelectFooter(time, selectedMode);
    }

    private static void DrawModeSelectTitle(float time)
    {
        const int TitleFontSize = 80;
        const int SubtitleFontSize = 18;
        const int TitleY = 28;

        string titleText = GameSettings.WindowTitle;
        int titleWidth = Raylib.MeasureText(titleText, TitleFontSize);
        Raylib.DrawText(titleText, GameSettings.ScreenWidth / 2 - titleWidth / 2, TitleY, TitleFontSize, Color(255, 255, 255, 235));

        float pulse = MathF.Sin(time * 2.5f) * 0.5f + 0.5f;
        float baalSize = 32f + pulse * 12f;
        float baalRot = time * 45f;
        float baalCentreX = GameSettings.ScreenWidth / 2f + titleWidth / 2f + 44f;
        float baalCentreY = TitleY + 38f;

        Raylib.DrawRectanglePro(
            new Rectangle(baalCentreX, baalCentreY, baalSize + 14, baalSize + 14),
            new Vector2((baalSize + 14) * 0.5f, (baalSize + 14) * 0.5f),
            baalRot, Color(255, 255, 255, (int)(25 + pulse * 40)));

        Raylib.DrawRectanglePro(
            new Rectangle(baalCentreX, baalCentreY, baalSize, baalSize),
            new Vector2(baalSize * 0.5f, baalSize * 0.5f),
            baalRot, Color(255, 255, 255, (int)(120 + pulse * 135)));

        string subtitleText = "SELECT MODE";
        int subtitleWidth = Raylib.MeasureText(subtitleText, SubtitleFontSize);

        Raylib.DrawText(
            subtitleText,
            GameSettings.ScreenWidth / 2 - subtitleWidth / 2, TitleY + 90,
            SubtitleFontSize, Color(180, 180, 180, 140));
    }

    private static void DrawModeSelectFooter(float time, GameMode selectedMode)
    {
        const int NavFontSize = 16;
        const int DiffFontSize = 15;
        const int ConfirmFontSize = 20;

        float blink = MathF.Sin(time * 3.5f) * 0.5f + 0.5f;

        string modeNav = "LEFT / RIGHT  -  switch mode";
        int modeNavW = Raylib.MeasureText(modeNav, NavFontSize);

        Raylib.DrawText(
            modeNav,
            GameSettings.ScreenWidth / 2 - modeNavW / 2,
            GameSettings.ScreenHeight - 62,
            NavFontSize, Color(255, 200, 80, (int)(80 + blink * 140)));

        string diffNav = selectedMode == GameMode.OnePlayer ? "UP / DOWN  -  change difficulty" : "Select  1 PLAYER  to choose difficulty";
        int diffNavW = Raylib.MeasureText(diffNav, DiffFontSize);

        Raylib.DrawText(
            diffNav,
            GameSettings.ScreenWidth / 2 - diffNavW / 2,
            GameSettings.ScreenHeight - 42,
            DiffFontSize, Color(180, 180, 180,
            selectedMode == GameMode.OnePlayer ? (int)(70 + blink * 120) : 70));

        string confirmText = "SPACE / A  -  START";
        int confirmWidth = Raylib.MeasureText(confirmText, ConfirmFontSize);

        Raylib.DrawText(
            confirmText,
            GameSettings.ScreenWidth / 2 - confirmWidth / 2,
            GameSettings.ScreenHeight - 20,
            ConfirmFontSize, Color(255, 220, 80, (int)(110 + blink * 145)));
    }

    private static void DrawOnePlayerBox(float time, int x, int y, int width, int height, bool isSelected, AiDifficulty difficulty)
    {
        DrawBoxFrame(time, x, y, width, height, isSelected);

        DrawBoxTitle(x, y, width, "1 PLAYER", isSelected);
        DrawBoxTagline(x, y, width, "You  vs  CPU", isSelected);
        DrawBoxDivider(x, y, width, dividerY: 70);

        string[] controls = ["W / S  or  Gamepad 1", "SPACE / A  to serve"];
        DrawBoxControls(x, y, width, controls, startY: 78, isSelected);

        DrawBoxDivider(x, y, width, dividerY: 118);
        DrawDifficultySelector(time, x, y, width, difficulty, isSelected);
    }

    private static void DrawTwoPlayersBox(float time, int x, int y, int width, int height, bool isSelected)
    {
        DrawBoxFrame(time, x, y, width, height, isSelected);
        DrawBoxTitle(x, y, width, "2 PLAYERS", isSelected);
        DrawBoxTagline(x, y, width, "Local  versus", isSelected);
        DrawBoxDivider(x, y, width, dividerY: 70);

        string[] controls = [
            "W / S  or  GP1  -  Left",
            "UP / DOWN  or  GP2  -  Right",
            string.Empty,
            "SPACE / A  to serve"
        ];
        DrawBoxControls(x, y, width, controls, startY: 82, isSelected);
    }

    private static void DrawBoxFrame(float time, int x, int y, int width, int height, bool isSelected)
    {
        const int SelectedFillAlpha = 20;
        const int UnselectedFillAlpha = 7;
        const int UnselectedBorderAlpha = 55;
        const int ActiveBarWidth = 4;

        int fillAlpha = isSelected ? SelectedFillAlpha : UnselectedFillAlpha;
        Raylib.DrawRectangle(x, y, width, height, Color(255, 200, 60, fillAlpha));

        if (isSelected)
        {
            float pulse = MathF.Sin(time * 5f) * 0.5f + 0.5f;
            int borderAlpha = (int)(140 + pulse * 115);

            Raylib.DrawRectangle(x, y, ActiveBarWidth, height, Color(255, 200, 60, borderAlpha));
            Raylib.DrawRectangle(x + width - ActiveBarWidth, y, ActiveBarWidth, height, Color(255, 200, 60, borderAlpha));
            Raylib.DrawRectangle(x, y, width, ActiveBarWidth, Color(255, 200, 60, borderAlpha));
            Raylib.DrawRectangle(x, y + height - ActiveBarWidth, width, ActiveBarWidth, Color(255, 200, 60, borderAlpha));
        }
        else
        {
            Raylib.DrawRectangleLines(x, y, width, height, Color(255, 255, 255, UnselectedBorderAlpha));
        }
    }

    private static void DrawBoxTitle(int x, int y, int width, string text, bool isSelected)
    {
        const int TitleFontSize = 28;
        const int TitleOffsetY = 14;
        int textWidth = Raylib.MeasureText(text, TitleFontSize);
        Raylib.DrawText(text, x + width / 2 - textWidth / 2, y + TitleOffsetY, TitleFontSize, isSelected ? Color(255, 220, 80, 255) : Color(200, 200, 200, 180));
    }

    private static void DrawBoxTagline(int x, int y, int width, string text, bool isSelected)
    {
        const int TaglineFontSize = 14;
        const int TaglineOffsetY = 48;
        int textWidth = Raylib.MeasureText(text, TaglineFontSize);
        Raylib.DrawText(text, x + width / 2 - textWidth / 2, y + TaglineOffsetY, TaglineFontSize, Color(160, 160, 160, isSelected ? 200 : 110));
    }

    private static void DrawBoxDivider(int x, int y, int width, int dividerY)
    {
        const int DividerAlpha = 28;
        const int DividerPadding = 16;
        Raylib.DrawRectangle(x + DividerPadding, y + dividerY, width - DividerPadding * 2, 1, Color(255, 255, 255, DividerAlpha));
    }

    private static void DrawBoxControls(int x, int y, int width, string[] controlLines, int startY, bool isSelected)
    {
        const int ControlFontSize = 13;
        const int LineSpacing = 20;
        int lineY = y + startY;

        foreach (string line in controlLines)
        {
            if (line.Length > 0)
            {
                int lineWidth = Raylib.MeasureText(line, ControlFontSize);
                Raylib.DrawText(line, x + width / 2 - lineWidth / 2, lineY, ControlFontSize,
                    Color(140, 190, 220, isSelected ? 170 : 90));
            }
            lineY += LineSpacing;
        }
    }

    private static void DrawDifficultySelector(float time, int x, int y, int width, AiDifficulty currentDifficulty, bool isSelected)
    {
        const int LabelFontSize = 13;
        const int LabelOffsetY = 126;
        const int ButtonHeight = 36;
        const int ButtonSpacing = 6;
        const int ButtonMarginX = 14;
        const int ButtonStartY = 148;
        const int ButtonFontSize = 14;
        const int FlavorFontSize = 13;

        string difficultyLabel = "DIFFICULTY";
        int labelWidth = Raylib.MeasureText(difficultyLabel, LabelFontSize);
        Raylib.DrawText(difficultyLabel, x + width / 2 - labelWidth / 2, y + LabelOffsetY, LabelFontSize, Color(160, 160, 160, isSelected ? 180 : 80));

        var difficultyOptions = new[] { AiDifficulty.Easy, AiDifficulty.Medium, AiDifficulty.Hard };
        var buttonColors = new[] { Color(80, 220, 120, 255), Color(255, 200, 60, 255), Color(255, 80, 60, 255) };
        int buttonWidth = (width - ButtonMarginX * 2 - ButtonSpacing * 2) / 3;
        int buttonRowY = y + ButtonStartY;

        for (int i = 0; i < difficultyOptions.Length; i++)
        {
            bool isCurrentChoice = difficultyOptions[i] == currentDifficulty;
            int buttonX = x + ButtonMarginX + i * (buttonWidth + ButtonSpacing);
            Color buttonColor = buttonColors[i];

            if (isCurrentChoice && isSelected)
            {
                float pulse = MathF.Sin(time * 5f) * 0.5f + 0.5f;
                Raylib.DrawRectangle(buttonX, buttonRowY, buttonWidth, ButtonHeight, new Color(buttonColor.R, buttonColor.G, buttonColor.B, (byte)(55 + pulse * 40)));
                Raylib.DrawRectangleLines(buttonX, buttonRowY, buttonWidth, ButtonHeight, new Color(buttonColor.R, buttonColor.G, buttonColor.B, (byte)220));
            }
            else
            {
                Raylib.DrawRectangleLines(
                    buttonX,
                    buttonRowY,
                    buttonWidth,
                    ButtonHeight,
                    new Color(buttonColor.R, buttonColor.G, buttonColor.B, (byte)(isSelected ? (isCurrentChoice ? 180 : 55) : 28)));
            }

            string buttonLabel = DifficultyProfile.For(difficultyOptions[i]).Label;
            int labelW = Raylib.MeasureText(buttonLabel, ButtonFontSize);
            byte labelAlpha = (byte)(isSelected ? (isCurrentChoice ? 255 : 110) : 48);

            Raylib.DrawText(
                buttonLabel,
                buttonX + buttonWidth / 2 - labelW / 2,
                buttonRowY + 11,
                ButtonFontSize,
                new Color(buttonColor.R, buttonColor.G, buttonColor.B, labelAlpha));
        }

        if (isSelected)
        {
            string flavorText = DifficultyProfile.For(currentDifficulty).FlavorText;
            int flavorWidth = Raylib.MeasureText(flavorText, FlavorFontSize);

            Raylib.DrawText(
                flavorText,
                x + width / 2 - flavorWidth / 2,
                buttonRowY + ButtonHeight + 10,
                FlavorFontSize, Color(200, 200, 200, 160));
        }
    }
}