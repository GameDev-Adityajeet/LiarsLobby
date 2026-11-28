using System.Collections.Generic;

public static class PlayerProfiles
{
    public static IReadOnlyList<PlayerProfile> CreateDefault()
    {
        return new List<PlayerProfile>
        {
            new PlayerProfile(PlayerRole.Random, "Random (taps anything)", 0.25f,
                random => new RandomStrategy(random)),

            new PlayerProfile(PlayerRole.OneTrick, "One-Trick (Plumber + Friendly)", 0.20f,
                random => new OneTrickStrategy("claim_plumber", "tactic_friendly")),

            new PlayerProfile(PlayerRole.Storyteller, "Storyteller (one identity, random tactics)", 0.35f,
                random => new StorytellerStrategy(random)),

            new PlayerProfile(PlayerRole.Expert, "Expert (perfect information)", 0.20f,
                random => new ExpertStrategy(random))
        };
    }
}