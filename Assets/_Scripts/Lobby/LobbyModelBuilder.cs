using System;

public sealed class LobbyModelBuilder
{
    private const string NobodyRemembersLine = "Nobody remembers you. Yet.";

    private readonly IContentRepository<GuardArchetypeSO> _guards;
    private readonly IContentRepository<ClaimSO> _claims;
    private readonly IContentRepository<TacticSO> _tactics;
    private readonly IGuardMemoryReader _memory;
    private readonly IGreetingProvider _greetings;

    public LobbyModelBuilder(
        IContentRepository<GuardArchetypeSO> guards,
        IContentRepository<ClaimSO> claims,
        IContentRepository<TacticSO> tactics,
        IGuardMemoryReader memory,
        IGreetingProvider greetings)
    {
        _guards = guards ?? throw new ArgumentNullException(nameof(guards));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _tactics = tactics ?? throw new ArgumentNullException(nameof(tactics));
        _memory = memory ?? throw new ArgumentNullException(nameof(memory));
        _greetings = greetings ?? throw new ArgumentNullException(nameof(greetings));
    }

    public LobbyModel Build(SaveData data)
    {
        if (data == null)
        {
            throw new ArgumentNullException(nameof(data));
        }

        int remembering = 0;

        foreach (GuardArchetypeSO guard in _guards.All)
        {
            if (guard != null && _memory.TryGet(guard.Id, out GuardMemory ignored))
            {
                remembering++;
            }
        }

        GuardArchetypeSO wanted = WantedGuardPicker.Pick(_guards.All, _memory);
        string line = NobodyRemembersLine;

        if (wanted != null)
        {
            string greeting = _greetings.GetGreeting(wanted);

            if (!string.IsNullOrEmpty(greeting))
            {
                line = greeting;
            }
        }

        return new LobbyModel(
            data.rep,
            data.favors,
            data.runsPlayed,
            data.gatesPassed,
            data.gatesCaught,
            data.vaultsCracked,
            remembering,
            NextUnlockFinder.Find(data.rep, _claims, _tactics),
            wanted,
            line);
    }
}