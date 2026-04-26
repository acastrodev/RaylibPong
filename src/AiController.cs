using Raylib_cs;

namespace RaylibPong.src;

public sealed class AiController
{
    private DifficultyProfile _profile;

    private float _targetCentreY;
    private float _reactionCooldown;
    private float _predictionErrorOffset;
    private float _lastRawPrediction;

    private const float TargetShiftThreshold = 10f;

    public AiController() => Reset();

    public void SetDifficulty(AiDifficulty difficulty)
    {
        _profile = DifficultyProfile.For(difficulty);
        Reset();
    }

    public void Reset()
    {
        _targetCentreY = GameSettings.ScreenHeight * 0.5f;
        _reactionCooldown = 0f;
        _predictionErrorOffset = 0f;
        _lastRawPrediction = GameSettings.ScreenHeight * 0.5f;
    }


    public void Update(float deltaTime, Paddle paddle, List<Ball> activeBalls)
    {
        Ball? mostDangerousBall = FindApproachingBall(paddle, activeBalls);
        _reactionCooldown -= deltaTime;

        if (mostDangerousBall != null)
        {
            float ballDistance = MathF.Abs(paddle.PositionX - mostDangerousBall.Position.X);
            bool isFarAway = ballDistance > (GameSettings.ScreenWidth * 0.65f);

            if (isFarAway)
            {
                _targetCentreY = Raymath.Lerp(_targetCentreY, GameSettings.ScreenHeight * 0.5f, deltaTime * 1.5f);
            }
            else if (_reactionCooldown <= 0f)
            {
                _reactionCooldown = _profile.ReactionDelay;

                float rawPrediction = ComputeTargetY(paddle, mostDangerousBall);
                
                MaybeRefreshErrorOffset(rawPrediction, mostDangerousBall, paddle);
                
                _targetCentreY = rawPrediction + _predictionErrorOffset;
            }
        }
        else
        {
            _targetCentreY = Raymath.Lerp(_targetCentreY, GameSettings.ScreenHeight * 0.5f, deltaTime);
        }

        MovePaddleTowardTarget(deltaTime, paddle);
    }

    private static Ball? FindApproachingBall(Paddle paddle, List<Ball> balls)
    {
        Ball? closest = null;
        float closestDist = float.MaxValue;

        foreach (var ball in balls)
        {
            if (!ball.IsActive || ball.Velocity.X <= 0f)
            {
                continue;
            }

            float distanceToPaddle = paddle.PositionX - ball.Position.X;

            if (distanceToPaddle > 0f && distanceToPaddle < closestDist)
            {
                closestDist = distanceToPaddle;
                closest = ball;
            }
        }
        return closest;
    }

    private float ComputeTargetY(Paddle paddle, Ball? threatBall)
    {
        if (threatBall == null) return GameSettings.ScreenHeight * 0.5f;

        float approachSpeed = MathF.Max(1f, threatBall.Velocity.X);
        float distance = paddle.PositionX - threatBall.Position.X;
        float timeToArrive = distance / approachSpeed;

        float rawLandingY = threatBall.Position.Y + (threatBall.Velocity.Y * timeToArrive);
        float bouncedLandingY = SimulateBounces(rawLandingY);
        float distanceFactor = Math.Clamp(distance / GameSettings.ScreenWidth, 0f, 1f);
        float focus = _profile.PredictAccuracy - (distanceFactor * 0.2f);

        float targetY = bouncedLandingY * focus + (GameSettings.ScreenHeight * 0.5f) * (1f - focus);
        float intentOffset = (GameSettings.PaddleHeight * 0.4f) * _profile.Aggression;
        if (threatBall.Position.Y < GameSettings.ScreenHeight * 0.5f) intentOffset *= -1;

        return targetY + intentOffset;
    }

    private void MaybeRefreshErrorOffset(float rawPrediction, Ball? ball, Paddle paddle)
    {
        float travelLine = MathF.Abs(rawPrediction - _lastRawPrediction);

        if (travelLine > TargetShiftThreshold || ball == null)
        {
            float distance = (ball != null) ? MathF.Abs(paddle.PositionX - ball.Position.X) : 0f;
            float distanceScalar = 1.0f + (distance / GameSettings.ScreenWidth);
            float speedScalar = (ball != null) ? 1.0f + (MathF.Abs(ball.Velocity.Y) / 500f) : 1.0f;

            float maxError = _profile.PredictionError * distanceScalar * speedScalar;

            _predictionErrorOffset = (Random.Shared.NextSingle() - 0.5f) * 2f * maxError;
            _lastRawPrediction = rawPrediction;
        }
    }

    private void MovePaddleTowardTarget(float deltaTime, Paddle paddle)
    {
        float distanceToTarget = _targetCentreY - paddle.CentreY;
        float absDist = MathF.Abs(distanceToTarget);

        if (absDist < 2f)
        {
            return;
        }

        float slowingDistance = 60f;
        float speedModifier = Math.Clamp(absDist / slowingDistance, 0.15f, 1.0f);

        float maxMoveThisFrame = _profile.MaxPaddleSpeed * speedModifier * deltaTime;
        float actualMove = Math.Clamp(distanceToTarget, -maxMoveThisFrame, maxMoveThisFrame);

        paddle.CentreY += actualMove;
        paddle.CurrentVelocityY = actualMove / deltaTime;
    }

    private static float SimulateBounces(float y)
    {
        float screenHeight = GameSettings.ScreenHeight;

        y = ((y % (screenHeight * 2f)) + screenHeight * 2f) % (screenHeight * 2f);

        if (y > screenHeight)
        {
            y = screenHeight * 2f - y;
        }

        return y;
    }
}
