using System;
using System.Collections.Generic;

public sealed class TellAnimationLibrary : ITellAnimationSource
{
    private readonly Dictionary<TellType, ITellAnimation> _animations = new Dictionary<TellType, ITellAnimation>();

    public ITellAnimation Idle { get; } = new IdleTell();

    public TellAnimationLibrary Register(TellType type, ITellAnimation animation)
    {
        if (animation == null)
        {
            throw new ArgumentNullException(nameof(animation));
        }

        _animations[type] = animation;
        return this;
    }

    public ITellAnimation Get(TellType type)
    {
        return _animations.TryGetValue(type, out ITellAnimation animation) ? animation : Idle;
    }

    public static TellAnimationLibrary CreateDefault()
    {
        return new TellAnimationLibrary()
            .Register(TellType.EyesCoin, new EyesCoinTell())
            .Register(TellType.Twitch, new TwitchTell())
            .Register(TellType.Yawn, new YawnTell())
            .Register(TellType.Preen, new PreenTell())
            .Register(TellType.Salute, new SaluteTell())
            .Register(TellType.LeanIn, new LeanInTell());
    }
}