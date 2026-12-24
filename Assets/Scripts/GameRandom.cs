using System;

public class GameRandom
{
    private Random _random;

    private GameRandom()
    {
        SetSeed(Environment.TickCount);
    }

    public static GameRandom Instance { get; } = new GameRandom();

    public int Seed { get; private set; }

    public void SetSeed(int seed)
    {
        Seed = seed;
        _random = new Random(seed);
    }

    public int Range(int minInclusive, int maxExclusive)
    {
        return _random.Next(minInclusive, maxExclusive);
    }

    public float Range(float minInclusive, float maxExclusive)
    {
        return minInclusive + (float)_random.NextDouble() * (maxExclusive - minInclusive);
    }

    public bool IsLucky(float chance)
    {
        return _random.NextDouble() < chance;
    }
}