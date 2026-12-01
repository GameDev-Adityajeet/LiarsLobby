using System;
using System.Collections.Generic;

public sealed class HeatModel
{
    public int Level { get; }
    public int MaxLevel { get; }
    public string Alias { get; }
    public string ShiftLine { get; }
    public int RememberingGuards { get; }

    public HeatModel(int level, int maxLevel, string alias, string shiftLine, int rememberingGuards)
    {
        Level = level;
        MaxLevel = maxLevel;
        Alias = alias ?? string.Empty;
        ShiftLine = shiftLine ?? string.Empty;
        RememberingGuards = rememberingGuards;
    }
}

public sealed class HeatModelBuilder
{
    public const int MaxLevel = 5;

    private const string NobodyAlias = "The Nobody";
    private const string FallbackAlias = "The Stranger";

    private static readonly Dictionary<string, string> Aliases = new Dictionary<string, string>
    {
        { "claim_plumber", "The Plumber" },
        { "claim_delivery", "The Delivery Guy" },
        { "claim_newhire", "The New Hire" },
        { "claim_inspector", "The Inspector" },
        { "claim_onlist", "The Guest" },
        { "claim_cousin", "The Cousin" }
    };

    private readonly IContentRepository<GuardArchetypeSO> _guards;
    private readonly IContentRepository<ClaimSO> _claims;
    private readonly IGuardMemoryReader _memory;

    public HeatModelBuilder(
        IContentRepository<GuardArchetypeSO> guards,
        IContentRepository<ClaimSO> claims,
        IGuardMemoryReader memory)
    {
        _guards = guards ?? throw new ArgumentNullException(nameof(guards));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _memory = memory ?? throw new ArgumentNullException(nameof(memory));
    }

    public HeatModel Build()
    {
        int remembering = 0;
        int suspicious = 0;
        int askedAbout = 0;
        GuardMemory newest = null;

        foreach (GuardArchetypeSO guard in _guards.All)
        {
            if (guard == null || !_memory.TryGet(guard.Id, out GuardMemory memory))
            {
                continue;
            }

            remembering++;

            if (memory.fooledClaimIds != null && memory.fooledClaimIds.Count > 0)
            {
                suspicious++;
            }

            if (memory.respect)
            {
                askedAbout++;
            }

            if (newest == null || IsNewer(memory, newest))
            {
                newest = memory;
            }
        }

        string alias = newest == null ? NobodyAlias : AliasFor(newest.lastClaimId);

        return new HeatModel(
            Math.Min(MaxLevel, remembering),
            MaxLevel,
            alias,
            BuildShiftLine(suspicious, askedAbout),
            remembering);
    }

    private static bool IsNewer(GuardMemory candidate, GuardMemory current)
    {
        if (candidate.lastSeenDay != current.lastSeenDay)
        {
            return candidate.lastSeenDay > current.lastSeenDay;
        }

        return candidate.respect && !current.respect;
    }

    private string AliasFor(string claimId)
    {
        if (!string.IsNullOrEmpty(claimId))
        {
            if (Aliases.TryGetValue(claimId, out string alias))
            {
                return alias;
            }

            if (_claims.TryGet(claimId, out ClaimSO claim) && !string.IsNullOrWhiteSpace(claim.DisplayName))
            {
                return "The " + claim.DisplayName;
            }
        }

        return FallbackAlias;
    }

    private static string BuildShiftLine(int suspicious, int askedAbout)
    {
        List<string> parts = new List<string>();

        if (suspicious > 0)
        {
            parts.Add(GuardCount(suspicious) + " you fooled " + (suspicious == 1 ? "is" : "are") + " now suspicious.");
        }

        if (askedAbout > 0)
        {
            parts.Add(GuardCount(askedAbout) + " asked about you.");
        }

        if (parts.Count == 0)
        {
            return "Shift change: all quiet. Nobody is looking for you.";
        }

        return "Shift change: " + string.Join(" ", parts);
    }

    private static string GuardCount(int count)
    {
        return count == 1 ? "1 guard" : count + " guards";
    }
}