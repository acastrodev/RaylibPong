using Raylib_cs;

namespace RaylibPong.src;

public enum GameScreen { ModeSelect, Playing, Paused, GameOver }
public enum GameMode { OnePlayer, TwoPlayer }
public enum AiDifficulty { Easy, Medium, Hard }
public enum ScoredSide { None, Left, Right }

public readonly struct DifficultyProfile(float reactionDelay, float maxPaddleSpeed, float predictionError, float predictAccuracy, float aggression, string label, string flavorText)
{
    public readonly float ReactionDelay = reactionDelay;
    public readonly float MaxPaddleSpeed = maxPaddleSpeed;
    public readonly float PredictionError = predictionError;
    public readonly float PredictAccuracy = predictAccuracy;
    public readonly float Aggression = aggression;
    public readonly string Label = label;
    public readonly string FlavorText = flavorText;

    public static readonly DifficultyProfile Easy = new(0.20f, 520f, 25f, 0.85f, 0.4f, "EASY", "Are you a baby?");
    public static readonly DifficultyProfile Medium = new(0.15f, 520f, 15f, 0.87f, 0.6f, "MEDIUM", "The real deal");
    public static readonly DifficultyProfile Hard = new(0.08f, 520f, 10f, 0.98f, 0.8f, "HARD", "Merciless");

    public static DifficultyProfile For(AiDifficulty difficulty) => difficulty switch
    {
        AiDifficulty.Easy => Easy,
        AiDifficulty.Medium => Medium,
        AiDifficulty.Hard => Hard,
        _ => Medium
    };
}

public static class GameSettings
{
    public const int ScreenWidth = 1280;
    public const int ScreenHeight = 720;
    public const string WindowTitle = "RAYLIB PONG";
    public const int TargetFps = 60;

    public const int PointsToWin = 7;

    public const float PaddleWidth = 14f;
    public const float PaddleHeight = 100f;
    public const float PaddleSpeed = 520f;
    public const float PaddleMarginX = 48f;

    public const float BallSize = 18f;
    public const float BallStartSpeed = 380f;
    public const float BallMaxSpeed = 900f;
    public const float BallMaxAngle = MathF.PI / 3f;
    public const float BallPaddleInfluence = 0.25f;

    public const int RallyTier1Hits = 5;
    public const int RallyTier2Hits = 10;
    public const int RallyTier3Hits = 15;
    public const int RallySpeedTier1 = 5;
    public const int RallySpeedTier2 = 10;
    public const int RallySpeedTier3 = 15;
    public const float RallyMultiplierTier1 = 1.15f;
    public const float RallyMultiplierTier2 = 1.30f;
    public const float RallyMultiplierTier3 = 1.50f;

    public const int MaxSimultaneousBalls = 4;

    public const int TrailLength = 25;

    public const float ShakeOnPaddleHit = 0.45f;
    public const float ShakeOnWallBounce = 0.18f;
    public const float ShakeOnScore = 0.975f;
    public const float ShakeOnMultiBall = 0.675f;
    public const float ShakeDecayRate = 9.0f;
    public const float ShakeMaxOffset = 27f;

    public const int MaxParticles = 1024;

    public const float ServeDelaySeconds = 3.0f;

    public const int AudioSampleRate = 44100;
    public const int AudioChannels = 1;
    public const int AudioBitDepth = 16;

    public const int ScoreNumberFontSize = 72;
    public const int PipSize = 8;
    public const int PipGap = 5;

    static GameSettings()
    {
        RollNextMultiBallThreshold();
        RollNextMultiBallStepSize();
    }

    public static int RollNextMultiBallStepSize()
    {
        return Raylib.GetRandomValue(9, 12);
    }

    public static int RollNextMultiBallThreshold()
    {
        return Raylib.GetRandomValue(19, 22);
    }
}
