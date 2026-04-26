using Raylib_cs;
using System.Numerics;

namespace RaylibPong.src;

public sealed class Game(ISoundSystem soundSystem) : IDisposable
{
    private GameScreen _currentScreen = GameScreen.ModeSelect;
    private GameMode _selectedMode = GameMode.OnePlayer;
    private AiDifficulty _aiDifficulty = AiDifficulty.Medium;
    private float _screenTimer;

    private int _leftPlayerScore;
    private int _rightPlayerScore;
    private bool _waitingForServe = true;
    private int _lastScoringPlayer = 0;
    private float _serveCountdown;

    private readonly Paddle _leftPaddle = new(GameSettings.PaddleMarginX, Color(80, 180, 255, 255));
    private readonly Paddle _rightPaddle = new(GameSettings.ScreenWidth - GameSettings.PaddleMarginX - GameSettings.PaddleWidth, Color(255, 100, 80, 255));
    private readonly List<Ball> _activeBalls = [];
    private readonly List<Ball> _pendingSpawns = [];
    private readonly RallyTracker _rallyTracker = new();
    private readonly ScreenShake _screenShake = new();
    private readonly ParticleEmitter _particles = new();
    private readonly AiController _aiController = new();
    private readonly ISoundSystem _sounds = soundSystem;
    private readonly HudRenderer _hudRenderer = new();

    private int _lastDisplayedTier = -1;

    private static Color Color(int r, int g, int b, int a) => new((byte)r, (byte)g, (byte)b, (byte)a);

    public void Update()
    {
        float deltaTime = Raylib.GetFrameTime();
        _screenTimer += deltaTime;

        switch (_currentScreen)
        {
            case GameScreen.ModeSelect:
                UpdateModeSelectScreen();
                break;
            case GameScreen.Playing:
                UpdatePlayingScreen(deltaTime);
                break;
            case GameScreen.Paused:
                UpdatePausedScreen();
                break;
            case GameScreen.GameOver:
                UpdateGameOverScreen();
                break;
            default:
                break;
        }
    }

    public void Draw()
    {
        Raylib.BeginMode2D(_screenShake.ToCamera2D());

        switch (_currentScreen)
        {
            case GameScreen.ModeSelect:
                _hudRenderer.DrawModeSelectScreen(_screenTimer, _selectedMode, _aiDifficulty);
                break;
            case GameScreen.Playing:
            case GameScreen.Paused:
                DrawActivePlayfield();
                if (_currentScreen == GameScreen.Paused)
                {
                    _hudRenderer.DrawPauseOverlay();
                }
                break;
            case GameScreen.GameOver:
                DrawActivePlayfield();
                _hudRenderer.DrawGameOverOverlay(_leftPlayerScore, _rightPlayerScore, _screenTimer, _selectedMode, _aiDifficulty);
                break;
        }

        Raylib.EndMode2D();
    }

    private void DrawActivePlayfield()
    {
        float heat = _rallyTracker.NormalisedHeat;

        HudRenderer.DrawBackground(heat);

        _particles.Draw();
        _leftPaddle.Draw();
        _rightPaddle.Draw();

        Color ballTint = _rallyTracker.BallTint;

        foreach (var ball in _activeBalls)
        {
            if (ball.IsActive)
            {
                ball.Draw(ballTint, heat);
            }
        }

        _hudRenderer.DrawVignette(heat);

        _hudRenderer.DrawHud(
            _leftPlayerScore,
            _rightPlayerScore,
            _rallyTracker.HitCount,
            _selectedMode,
            _aiDifficulty,
            InputReader.IsGamepad1Connected(),
            InputReader.IsGamepad2Connected());

        _hudRenderer.DrawBanner(Raylib.GetFrameTime());

        if (_waitingForServe)
        {
            HudRenderer.DrawServeHint(_screenTimer, _serveCountdown);
        }
    }

    private void UpdateModeSelectScreen()
    {
        if (InputReader.MenuLeftPressed() || InputReader.MenuRightPressed())
        {
            _selectedMode = _selectedMode == GameMode.OnePlayer ? GameMode.TwoPlayer : GameMode.OnePlayer;
        }

        if (_selectedMode == GameMode.OnePlayer)
        {
            if (InputReader.MenuUpPressed())
            {
                _aiDifficulty = (AiDifficulty)Math.Max(0, (int)_aiDifficulty - 1);
            }

            if (InputReader.MenuDownPressed())
            {
                _aiDifficulty = (AiDifficulty)Math.Min(2, (int)_aiDifficulty + 1);
            }
        }

        bool altHeld = Raylib.IsKeyDown(KeyboardKey.LeftAlt) || Raylib.IsKeyDown(KeyboardKey.RightAlt);

        if (InputReader.ServePressed() && !altHeld)
        {
            StartMatch();
        }
    }

    private void UpdatePausedScreen()
    {
        if (InputReader.PausePressed() || InputReader.ServePressed())
        {
            _currentScreen = GameScreen.Playing;
        }

        if (InputReader.ReturnToMenuPressed())
        {
            ReturnToModeSelect();
        }
    }

    private void UpdateGameOverScreen()
    {
        if (_screenTimer > 1.5f && (InputReader.ServePressed() || InputReader.ReturnToMenuPressed()))
        {
            ReturnToModeSelect();
        }
    }

    private void UpdatePlayingScreen(float deltaTime)
    {
        if (InputReader.PausePressed())
        {
            _currentScreen = GameScreen.Paused;
            return;
        }

        if (InputReader.ReturnToMenuPressed())
        {
            ReturnToModeSelect();
        }

        _hudRenderer.Update(deltaTime);
        _screenShake.Update(deltaTime);
        _particles.Update(deltaTime);

        UpdateLeftPaddle(deltaTime);
        UpdateRightPaddle(deltaTime);

        if (_waitingForServe)
        {
            _serveCountdown -= deltaTime;

            ParkBallAtCentre();

            if (_serveCountdown <= 0f && InputReader.ServePressed())
            {
                LaunchServe();
            }

            return;
        }

        RunBallPhysics(deltaTime);
        FlushSpawnQueue();
        ProcessScoredBalls();
        CleanUpDeadBalls();
        CheckTierBanners();
    }

    private void UpdateLeftPaddle(float deltaTime)
    {
        float inputAxis = InputReader.Player1VerticalAxis();
        float previousY = _leftPaddle.CentreY;

        _leftPaddle.CentreY += inputAxis * GameSettings.PaddleSpeed * deltaTime;
        _leftPaddle.CurrentVelocityY = deltaTime > 0f ? (_leftPaddle.CentreY - previousY) / deltaTime : 0f;
        _leftPaddle.Update(deltaTime);
    }

    private void UpdateRightPaddle(float deltaTime)
    {
        if (_selectedMode == GameMode.TwoPlayer)
        {
            float inputAxis = InputReader.Player2VerticalAxis();
            float previousY = _rightPaddle.CentreY;
            _rightPaddle.CentreY += inputAxis * GameSettings.PaddleSpeed * deltaTime;
            _rightPaddle.CurrentVelocityY = deltaTime > 0f ? (_rightPaddle.CentreY - previousY) / deltaTime : 0f;
        }
        else
        {
            _aiController.Update(deltaTime, _rightPaddle, _activeBalls);
        }
        _rightPaddle.Update(deltaTime);
    }

    private void RunBallPhysics(float deltaTime)
    {
        _pendingSpawns.Clear();

        foreach (var ball in _activeBalls)
        {
            if (!ball.IsActive)
            {
                continue;
            }

            ball.Update(deltaTime);
            ball.ClampToMaxSpeed(GameSettings.BallMaxSpeed);
            HandleWallBounce(ball);
            HandlePaddleCollision(ball, _leftPaddle, isLeftPaddle: true);
            HandlePaddleCollision(ball, _rightPaddle, isLeftPaddle: false);
            MarkBallIfScored(ball);
        }
    }

    private void FlushSpawnQueue()
    {
        foreach (var newBall in _pendingSpawns)
        {
            _activeBalls.Add(newBall);
        }

        _pendingSpawns.Clear();
    }

    private void ProcessScoredBalls()
    {
        foreach (var ball in _activeBalls)
        {
            if (ball.IsActive) continue;

            if (ball.ScoredSide == ScoredSide.Left)
            {
                _rightPlayerScore++;
                _lastScoringPlayer = 0;
                _screenShake.AddTrauma(GameSettings.ShakeOnScore);
                _particles.EmitScoreExplosion(new Vector2(40, ball.Position.Y));
                _hudRenderer.FlashRightSide();
                _sounds.PlayScore();
            }
            else if (ball.ScoredSide == ScoredSide.Right)
            {
                _leftPlayerScore++;
                _lastScoringPlayer = 1;
                _screenShake.AddTrauma(GameSettings.ShakeOnScore);
                _particles.EmitScoreExplosion(new Vector2(GameSettings.ScreenWidth - 40, ball.Position.Y));
                _hudRenderer.FlashLeftSide();
                _sounds.PlayScore();
            }
        }
    }

    private void CleanUpDeadBalls()
    {
        bool anyScoredThisFrame = _activeBalls.Any(b => b.ScoredSide != ScoredSide.None);

        _activeBalls.RemoveAll(b => !b.IsActive);

        if (_activeBalls.Count == 0)
        {
            if (anyScoredThisFrame)
            {
                CheckWinCondition();
            }

            if (_currentScreen == GameScreen.Playing)
            {
                _rallyTracker.Reset();
                _lastDisplayedTier = -1;
                _waitingForServe = true;
                _serveCountdown = GameSettings.ServeDelaySeconds;
            }
        }
    }

    private void CheckTierBanners()
    {
        if (_rallyTracker.Tier <= _lastDisplayedTier)
        {
            return;
        }

        _lastDisplayedTier = _rallyTracker.Tier;

        string[] tierMessages = ["", "HEATING UP!", "BAAL AWAKENS!", "MAX CHAOS!"];

        if (_rallyTracker.Tier > 0 && _rallyTracker.Tier < tierMessages.Length)
        {
            _hudRenderer.ShowBanner(tierMessages[_rallyTracker.Tier]);
        }
    }

    private void ReturnToModeSelect()
    {
        _currentScreen = GameScreen.ModeSelect;
        _screenTimer = 0f;
    }

    private void StartMatch()
    {
        _leftPlayerScore = 0;
        _rightPlayerScore = 0;
        _rallyTracker.Reset();
        _particles.ClearAll();
        _activeBalls.Clear();
        _pendingSpawns.Clear();
        _waitingForServe = true;
        _serveCountdown = GameSettings.ServeDelaySeconds;
        _lastScoringPlayer = 0;
        _lastDisplayedTier = -1;
        _currentScreen = GameScreen.Playing;
        _screenTimer = 0f;
        _aiController.SetDifficulty(_aiDifficulty);
    }

    private void ParkBallAtCentre()
    {
        var centre = new Vector2(GameSettings.ScreenWidth * 0.5f, GameSettings.ScreenHeight * 0.5f);
        if (_activeBalls.Count == 0)
        {
            _activeBalls.Add(new Ball(centre, Vector2.Zero));
        }
        else
        {
            _activeBalls[0].Position = centre;
            _activeBalls[0].Velocity = Vector2.Zero;
            _activeBalls[0].ScoredSide = ScoredSide.None;
            _activeBalls[0].IsActive = true;
        }
    }

    private void LaunchServe()
    {
        _activeBalls.Clear();

        float directionX = _lastScoringPlayer == 1 ? -1f : 1f;
        float verticalAngle = (Random.Shared.NextSingle() - 0.5f) * 0.6f;
        var launchVelocity = Vector2.Normalize(new Vector2(directionX, verticalAngle)) * GameSettings.BallStartSpeed;
        var centre = new Vector2(GameSettings.ScreenWidth * 0.5f, GameSettings.ScreenHeight * 0.5f);

        _activeBalls.Add(new Ball(centre, launchVelocity));
        _waitingForServe = false;
    }

    private void CheckWinCondition()
    {
        if (_leftPlayerScore >= GameSettings.PointsToWin ||
            _rightPlayerScore >= GameSettings.PointsToWin)
        {
            _currentScreen = GameScreen.GameOver;
            _screenTimer = 0f;
            _screenShake.AddTrauma(1f);
        }
    }

    private void HandleWallBounce(Ball ball)
    {
        float halfSize = GameSettings.BallSize * 0.5f;

        if (ball.Position.Y - halfSize <= 0f)
        {
            ball.Position.Y = halfSize;
            ball.Velocity.Y = MathF.Abs(ball.Velocity.Y);
            _screenShake.AddTrauma(GameSettings.ShakeOnWallBounce);
            _particles.EmitWallBounce(ball.Position, _rallyTracker.BallTint);
            _sounds.PlayWallBounce();
        }
        else if (ball.Position.Y + halfSize >= GameSettings.ScreenHeight)
        {
            ball.Position.Y = GameSettings.ScreenHeight - halfSize;
            ball.Velocity.Y = -MathF.Abs(ball.Velocity.Y);
            _screenShake.AddTrauma(GameSettings.ShakeOnWallBounce);
            _particles.EmitWallBounce(ball.Position, _rallyTracker.BallTint);
            _sounds.PlayWallBounce();
        }
    }

    private void HandlePaddleCollision(Ball ball, Paddle paddle, bool isLeftPaddle)
    {
        var ballBounds = new Rectangle(
            ball.Position.X - GameSettings.BallSize * 0.5f,
            ball.Position.Y - GameSettings.BallSize * 0.5f,
            GameSettings.BallSize,
            GameSettings.BallSize);

        if (!Raylib.CheckCollisionRecs(ballBounds, paddle.BoundingRect))
        {
            return;
        }

        if (isLeftPaddle && ball.Velocity.X > 0f)
        {
            return;
        }

        if (!isLeftPaddle && ball.Velocity.X < 0f)
        {
            return;
        }

        bool shouldSpawnExtraBall = _rallyTracker.RegisterPaddleHit();

        float relativeHitPosition = Math.Clamp((ball.Position.Y - paddle.CentreY) / (GameSettings.PaddleHeight * 0.5f), -1f, 1f);
        float newSpeed = Math.Min(ball.Velocity.Length() * _rallyTracker.VelocityMultiplier, GameSettings.BallMaxSpeed);
        float exitAngle = relativeHitPosition * GameSettings.BallMaxAngle;
        float exitDirX = isLeftPaddle ? 1f : -1f;

        ball.Velocity = new Vector2(exitDirX * MathF.Cos(exitAngle) * newSpeed, MathF.Sin(exitAngle) * newSpeed);

        float paddleInfluence = Math.Clamp(paddle.CurrentVelocityY / GameSettings.PaddleSpeed, -1f, 1f);
        ball.Velocity.Y += paddleInfluence * newSpeed * GameSettings.BallPaddleInfluence;
        ball.Velocity.Y = Math.Clamp(ball.Velocity.Y, -newSpeed * 0.95f, newSpeed * 0.95f);

        ball.Position.X = isLeftPaddle
            ? paddle.PositionX + GameSettings.PaddleWidth + GameSettings.BallSize * 0.5f + 1f
            : paddle.PositionX - GameSettings.BallSize * 0.5f - 1f;

        _screenShake.AddTrauma(GameSettings.ShakeOnPaddleHit * (1f + _rallyTracker.NormalisedHeat));

        paddle.TriggerHitAnimation();

        _particles.EmitPaddleHit(ball.Position, ball.Velocity, _rallyTracker.BallTint);
        _hudRenderer.PulseVignette(_rallyTracker.NormalisedHeat * 0.5f);
        _sounds.PlayPaddleHit(_rallyTracker.NormalisedHeat);

        if (shouldSpawnExtraBall && TotalBallCount() < GameSettings.MaxSimultaneousBalls)
        {
            _pendingSpawns.Add(SpawnExtraBallFrom(ball));
            _screenShake.AddTrauma(GameSettings.ShakeOnMultiBall);
            _hudRenderer.ShowBanner($"MULTI BALL  x{TotalBallCount()}!");
            _sounds.PlayMultiBallSpawn();
        }
    }

    private static void MarkBallIfScored(Ball ball)
    {
        float halfSize = GameSettings.BallSize * 0.5f;
        if (ball.Position.X + halfSize < 0f)
        {
            ball.ScoredSide = ScoredSide.Left;
            ball.IsActive = false;
        }
        else if (ball.Position.X - halfSize > GameSettings.ScreenWidth)
        {
            ball.ScoredSide = ScoredSide.Right;
            ball.IsActive = false;
        }
    }

    private static Ball SpawnExtraBallFrom(Ball sourceBall)
    {
        float sourceAngle = MathF.Atan2(sourceBall.Velocity.Y, sourceBall.Velocity.X);
        float angleOffset = (Random.Shared.NextSingle() - 0.5f) * MathF.PI * 0.5f;
        float speed = sourceBall.Velocity.Length();
        float spawnAngle = sourceAngle + angleOffset;

        return new Ball(sourceBall.Position, new Vector2(MathF.Cos(spawnAngle) * speed, MathF.Sin(spawnAngle) * speed));
    }

    private int TotalBallCount() => _activeBalls.Count + _pendingSpawns.Count;

    public void Dispose() => _sounds.Dispose();
}
