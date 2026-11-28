using System;

public sealed class PlayerProfile
{
    private readonly Func<System.Random, IPlayerStrategy> _factory;

    public PlayerRole Role { get; }
    public string Name { get; }
    public float Weight { get; }

    public PlayerProfile(PlayerRole role, string name, float weight, Func<System.Random, IPlayerStrategy> factory)
    {
        if (float.IsNaN(weight) || weight < 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(weight), "The weight cannot be negative.");
        }

        Role = role;
        Name = name ?? string.Empty;
        Weight = weight;
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    public IPlayerStrategy CreateStrategy(System.Random random)
    {
        if (random == null)
        {
            throw new ArgumentNullException(nameof(random));
        }

        return _factory(random);
    }
}