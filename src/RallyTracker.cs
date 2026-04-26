using Raylib_cs;

namespace RaylibPong.src;

public sealed class RallyTracker
{
    public int HitCount { get; private set; }
    public float VelocityMultiplier { get; private set; } = 1f;
    public int Tier { get; private set; }

    private int _nextMultiBallThreshold;

    public RallyTracker()
    {
        Reset();
    }

    public bool RegisterPaddleHit()
    {
        HitCount++;
        RefreshTierAndMultiplier();

        if (HitCount >= _nextMultiBallThreshold)
        {
            _nextMultiBallThreshold += GameSettings.RollNextMultiBallStepSize();
            return true;
        }
        return false;
    }

    public void Reset()
    {
        HitCount = 0;
        VelocityMultiplier = 1f;
        Tier = 0;
        _nextMultiBallThreshold = GameSettings.RollNextMultiBallThreshold();
    }

    public float NormalisedHeat => Math.Min(1f, HitCount / 25f);

    public Color BallTint
    {
        get
        {
            float heat = NormalisedHeat;
            return new Color((byte)255, (byte)(255 - heat * 220), (byte)(255 - heat * 255), (byte)255);
        }
    }

    private void RefreshTierAndMultiplier()
    {
        switch (HitCount)
        {
            case >= GameSettings.RallySpeedTier3:
                Tier = 3;
                VelocityMultiplier = GameSettings.RallyMultiplierTier3;
                break;
            case >= GameSettings.RallySpeedTier2:
                Tier = 2;
                VelocityMultiplier = GameSettings.RallyMultiplierTier2;
                break;
            case >= GameSettings.RallySpeedTier1:
                Tier = 1;
                VelocityMultiplier = GameSettings.RallyMultiplierTier1;
                break;
            default:
                Tier = 0;
                VelocityMultiplier = 1f;
                break;
        }
    }
}
