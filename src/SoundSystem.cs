using Raylib_cs;
using System.Runtime.InteropServices;

namespace RaylibPong.src;

public interface ISoundSystem : IDisposable
{
    void PlayWallBounce();
    void PlayPaddleHit(float rallyHeat);
    void PlayScore();
    void PlayMultiBallSpawn();
}

public sealed class SoundSystem : ISoundSystem
{
    private readonly Sound _wallBounce;
    private readonly Sound _paddleHitBase;
    private readonly Sound _paddleHitHot;
    private readonly Sound _score;
    private readonly Sound _multiBall;

    private bool _disposed;

    public SoundSystem()
    {
        Raylib.InitAudioDevice();
        _wallBounce = GenerateTone(frequency: 220f, durationSeconds: 0.06f, volume: 0.35f, waveType: WaveType.Square);
        _paddleHitBase = GenerateTone(frequency: 440f, durationSeconds: 0.055f, volume: 0.50f, waveType: WaveType.Square);
        _paddleHitHot = GenerateTone(frequency: 660f, durationSeconds: 0.055f, volume: 0.55f, waveType: WaveType.Square);
        _score = GenerateTone(frequency: 180f, durationSeconds: 0.28f, volume: 0.60f, waveType: WaveType.Sine, decay: true);
        _multiBall = GenerateTone(frequency: 880f, durationSeconds: 0.12f, volume: 0.50f, waveType: WaveType.Sine);
    }

    public void PlayWallBounce() => Raylib.PlaySound(_wallBounce);
    public void PlayPaddleHit(float rallyHeat) => Raylib.PlaySound(rallyHeat > 0.5f ? _paddleHitHot : _paddleHitBase);
    public void PlayScore() => Raylib.PlaySound(_score);
    public void PlayMultiBallSpawn() => Raylib.PlaySound(_multiBall);

    private enum WaveType { Sine, Square, Sawtooth }

    private static unsafe Sound GenerateTone(float frequency, float durationSeconds, float volume, WaveType waveType, bool decay = false)
    {
        int sampleRate = GameSettings.AudioSampleRate;
        int totalSamples = (int)(sampleRate * durationSeconds);
        var samples = new short[totalSamples];

        for (int i = 0; i < totalSamples; i++)
        {
            float t = (float)i / sampleRate;
            float phase = t * frequency;
            float decayGain = decay ? 1f - (float)i / totalSamples : 1f;

            float raw = waveType switch
            {
                WaveType.Square => MathF.Sin(2f * MathF.PI * phase) >= 0f ? 1f : -1f,
                WaveType.Sawtooth => 2f * (phase - MathF.Floor(phase + 0.5f)),
                WaveType.Sine => MathF.Sin(2f * MathF.PI * phase),
                _ => MathF.Sin(2f * MathF.PI * phase)
            };

            samples[i] = (short)(raw * volume * decayGain * short.MaxValue);
        }

        var handle = GCHandle.Alloc(samples, GCHandleType.Pinned);
        var wave = new Wave
        {
            SampleCount = (uint)totalSamples,
            SampleRate = (uint)sampleRate,
            SampleSize = GameSettings.AudioBitDepth,
            Channels = GameSettings.AudioChannels,
            Data = (void*)handle.AddrOfPinnedObject()
        };

        var sound = Raylib.LoadSoundFromWave(wave);
        handle.Free();
        return sound;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Raylib.UnloadSound(_wallBounce);
        Raylib.UnloadSound(_paddleHitBase);
        Raylib.UnloadSound(_paddleHitHot);
        Raylib.UnloadSound(_score);
        Raylib.UnloadSound(_multiBall);
        Raylib.CloseAudioDevice();
    }
}

public sealed class NullSoundSystem : ISoundSystem
{
    public void PlayWallBounce() { }
    public void PlayPaddleHit(float rallyHeat) { }
    public void PlayScore() { }
    public void PlayMultiBallSpawn() { }
    public void Dispose() { }
}
