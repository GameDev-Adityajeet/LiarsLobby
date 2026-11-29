using System;
using System.Collections.Generic;

public sealed class CaseFileCard
{
    public GuardArchetypeSO Guard { get; }
    public bool Met { get; }
    public string Title { get; }
    public string StatsLine { get; }
    public string WeakLine { get; }
    public string ResistLine { get; }

    public CaseFileCard(GuardArchetypeSO guard, bool met, string title, string statsLine, string weakLine, string resistLine)
    {
        Guard = guard ?? throw new ArgumentNullException(nameof(guard));
        Met = met;
        Title = title ?? string.Empty;
        StatsLine = statsLine ?? string.Empty;
        WeakLine = weakLine ?? string.Empty;
        ResistLine = resistLine ?? string.Empty;
    }
}

public sealed class CaseFileModel
{
    public IReadOnlyList<CaseFileCard> Cards { get; }
    public int CluesFound { get; }
    public int CluesTotal { get; }

    public CaseFileModel(IReadOnlyList<CaseFileCard> cards, int cluesFound, int cluesTotal)
    {
        Cards = new List<CaseFileCard>(cards ?? Array.Empty<CaseFileCard>());
        CluesFound = cluesFound;
        CluesTotal = cluesTotal;
    }
}

public sealed class CaseFileModelBuilder
{
    private readonly IContentRepository<GuardArchetypeSO> _guards;
    private readonly IContentRepository<ClaimSO> _claims;
    private readonly IContentRepository<TacticSO> _tactics;
    private readonly ICaseFileReader _reader;

    public CaseFileModelBuilder(
        IContentRepository<GuardArchetypeSO> guards,
        IContentRepository<ClaimSO> claims,
        IContentRepository<TacticSO> tactics,
        ICaseFileReader reader)
    {
        _guards = guards ?? throw new ArgumentNullException(nameof(guards));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _tactics = tactics ?? throw new ArgumentNullException(nameof(tactics));
        _reader = reader ?? throw new ArgumentNullException(nameof(reader));
    }

    public CaseFileModel Build()
    {
        List<CaseFileCard> cards = new List<CaseFileCard>();
        int found = 0;
        int total = 0;

        foreach (GuardArchetypeSO guard in _guards.All)
        {
            if (guard == null)
            {
                continue;
            }

            int weakTotal = CountTotal(guard, true);
            int resistTotal = CountTotal(guard, false);
            total += weakTotal + resistTotal;

            if (!_reader.TryGet(guard.Id, out GuardFileEntry entry) || entry.timesMet <= 0)
            {
                cards.Add(new CaseFileCard(
                    guard, false, "???  -  not met yet", "Play a run to meet this guard.", "Weak to: ???", "Resists: ???"));
                continue;
            }

            List<string> weakNames = NamesFor(entry.weakIds);
            List<string> resistNames = NamesFor(entry.resistIds);

            found += Math.Min(weakNames.Count, weakTotal) + Math.Min(resistNames.Count, resistTotal);

            cards.Add(new CaseFileCard(
                guard,
                true,
                TitleFor(guard),
                "Met " + entry.timesMet + "   Passed " + entry.gatesPassed + "   Caught " + entry.gatesCaught,
                BuildLine("Weak to", weakNames, weakTotal),
                BuildLine("Resists", resistNames, resistTotal)));
        }

        return new CaseFileModel(cards, found, total);
    }

    private int CountTotal(GuardArchetypeSO guard, bool weak)
    {
        int count = 0;

        foreach (TacticSO tactic in _tactics.All)
        {
            if (tactic != null && (weak ? guard.IsWeakTo(tactic, null) : guard.Resists(tactic, null)))
            {
                count++;
            }
        }

        foreach (ClaimSO claim in _claims.All)
        {
            if (claim != null && (weak ? guard.IsWeakTo(null, claim) : guard.Resists(null, claim)))
            {
                count++;
            }
        }

        return count;
    }

    private List<string> NamesFor(List<string> ids)
    {
        List<string> names = new List<string>();

        if (ids == null)
        {
            return names;
        }

        foreach (string id in ids)
        {
            if (id.StartsWith(CaseFileService.TacticPrefix, StringComparison.Ordinal)
                && _tactics.TryGet(id.Substring(CaseFileService.TacticPrefix.Length), out TacticSO tactic))
            {
                names.Add(tactic.DisplayName);
            }
            else if (id.StartsWith(CaseFileService.ClaimPrefix, StringComparison.Ordinal)
                && _claims.TryGet(id.Substring(CaseFileService.ClaimPrefix.Length), out ClaimSO claim))
            {
                names.Add(claim.DisplayName);
            }
        }

        return names;
    }

    private static string TitleFor(GuardArchetypeSO guard)
    {
        List<string> tells = new List<string>();

        foreach (TraitSO trait in guard.Traits)
        {
            if (trait != null && !string.IsNullOrWhiteSpace(trait.TellDescription))
            {
                tells.Add(trait.TellDescription);
            }
        }

        return tells.Count == 0
            ? guard.DisplayName
            : guard.DisplayName + "  -  " + string.Join(", ", tells);
    }

    private static string BuildLine(string label, List<string> names, int total)
    {
        int shown = Math.Min(names.Count, total);
        List<string> parts = names.GetRange(0, shown);

        for (int i = shown; i < total; i++)
        {
            parts.Add("?");
        }

        return parts.Count == 0 ? label + ": nothing" : label + ": " + string.Join(", ", parts);
    }
}