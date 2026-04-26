using Raylib_cs;
using System.Numerics;

namespace RaylibPong.src;

public struct Particle
{
    public Vector2 Position;
    public Vector2 Velocity;
    public float RemainingLife;
    public float TotalLife;
    public float StartSize;
    public Color StartColor;
    public bool IsAlive;
}

public sealed class ParticleEmitter
{
    private readonly Particle[] _pool = new Particle[GameSettings.MaxParticles];

    private void Emit(Vector2 position, Vector2 velocity, float lifetimeSeconds, float size, Color color)
    {
        for (int i = 0; i < _pool.Length; i++)
        {
            if (_pool[i].IsAlive)
            {
                continue;
            }

            _pool[i] = new Particle
            {
                Position = position,
                Velocity = velocity,
                RemainingLife = lifetimeSeconds,
                TotalLife = lifetimeSeconds,
                StartSize = size,
                StartColor = color,
                IsAlive = true
            };

            return;
        }
    }

    public void EmitWallBounce(Vector2 impactPosition, Color ballTint)
    {
        const int ParticleCount = 10;
        const float MinSpeed = 60f;
        const float MaxSpeed = 200f;
        const float MinLife = 0.35f;
        const float MaxLife = 0.55f;
        const float MinSize = 3f;
        const float MaxSize = 6f;

        for (int i = 0; i < ParticleCount; i++)
        {
            float angle = Random.Shared.NextSingle() * MathF.PI * 2f;
            float speed = MinSpeed + Random.Shared.NextSingle() * (MaxSpeed - MinSpeed);
            float life = MinLife + Random.Shared.NextSingle() * (MaxLife - MinLife);
            float size = MinSize + Random.Shared.NextSingle() * (MaxSize - MinSize);
            Emit(impactPosition, new Vector2(MathF.Cos(angle) * speed, MathF.Sin(angle) * speed), life, size, ballTint);
        }
    }

    public void EmitPaddleHit(Vector2 impactPosition, Vector2 ballVelocity, Color ballTint)
    {
        const int ParticleCount = 14;
        const float MinSpeed = 80f;
        const float MaxSpeed = 280f;
        const float SpreadStrength = 60f;
        const float MinLife = 0.30f;
        const float MaxLife = 0.55f;
        const float MinSize = 2f;
        const float MaxSize = 6f;

        Vector2 bounceDirection = Vector2.Normalize(ballVelocity);

        for (int i = 0; i < ParticleCount; i++)
        {
            float spread = (Random.Shared.NextSingle() - 0.5f) * 2f * SpreadStrength;
            float speed = MinSpeed + Random.Shared.NextSingle() * (MaxSpeed - MinSpeed);
            float life = MinLife + Random.Shared.NextSingle() * (MaxLife - MinLife);
            float size = MinSize + Random.Shared.NextSingle() * (MaxSize - MinSize);
            var vel = new Vector2(bounceDirection.X * speed, bounceDirection.Y * speed + spread);
            Emit(impactPosition, vel, life, size, ballTint);
        }
    }

    public void EmitScoreExplosion(Vector2 explosionOrigin)
    {
        const int ParticleCount = 48;
        const float MinSpeed = 120f;
        const float MaxSpeed = 440f;
        const float MinLife = 0.50f;
        const float MaxLife = 0.90f;
        const float MinSize = 3f;
        const float MaxSize = 8f;

        for (int i = 0; i < ParticleCount; i++)
        {
            float angle = Random.Shared.NextSingle() * MathF.PI * 2f;
            float speed = MinSpeed + Random.Shared.NextSingle() * (MaxSpeed - MinSpeed);
            float life = MinLife + Random.Shared.NextSingle() * (MaxLife - MinLife);
            float size = MinSize + Random.Shared.NextSingle() * (MaxSize - MinSize);
            byte r = (byte)(200 + Random.Shared.Next(55));
            byte g = (byte)(60 + Random.Shared.Next(120));
            var color = new Color(r, g, (byte)30, (byte)255);
            Emit(explosionOrigin, new Vector2(MathF.Cos(angle) * speed, MathF.Sin(angle) * speed), life, size, color);
        }
    }

    public void Update(float deltaTime)
    {
        const float DragFactor = 3f;
        for (int i = 0; i < _pool.Length; i++)
        {
            if (!_pool[i].IsAlive)
            {
                continue;
            }

            _pool[i].RemainingLife -= deltaTime;
            _pool[i].Velocity *= 1f - DragFactor * deltaTime;
            _pool[i].Position += _pool[i].Velocity * deltaTime;

            if (_pool[i].RemainingLife <= 0f)
            {
                _pool[i].IsAlive = false;
            }
        }
    }

    public void Draw()
    {
        for (int i = 0; i < _pool.Length; i++)
        {
            if (!_pool[i].IsAlive)
            {
                continue;
            }

            float lifeFraction = _pool[i].RemainingLife / _pool[i].TotalLife;
            float currentSize = _pool[i].StartSize * lifeFraction;
            var baseColor = _pool[i].StartColor;
            var drawColor = new Color(baseColor.R, baseColor.G, baseColor.B, (byte)(255 * lifeFraction));

            Raylib.DrawRectanglePro(new Rectangle(_pool[i].Position.X, _pool[i].Position.Y, currentSize, currentSize), new Vector2(currentSize * 0.5f, currentSize * 0.5f), 45f, drawColor);
        }
    }

    public void ClearAll()
    {
        for (int i = 0; i < _pool.Length; i++) _pool[i].IsAlive = false;
    }
}
