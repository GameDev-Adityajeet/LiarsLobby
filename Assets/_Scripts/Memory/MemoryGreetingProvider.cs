using System;
using System.Collections.Generic;

public interface IGreetingProvider
{
    string GetGreeting(GuardArchetypeSO guard);
}

public sealed class MemoryGreetingProvider : IGreetingProvider
{
    private const string DefaultFooled = "You again? You were the {claim} last time, right?";
    private const string DefaultCaught = "I remember the {claim} story. Don't try it twice.";

    private static readonly Dictionary<string, string> Nouns = new Dictionary<string, string>
    {
        { "claim_plumber", "plumber" },
        { "claim_delivery", "delivery guy" },
        { "claim_newhire", "new hire" },
        { "claim_inspector", "inspector" },
        { "claim_onlist", "guest on the list" },
        { "claim_cousin", "boss's cousin" }
    };

    private readonly IGuardMemoryReader _memory;
    private readonly ICallbackSource _callbacks;
    private readonly IContentRepository<ClaimSO> _claims;

    public MemoryGreetingProvider(IGuardMemoryReader memory, ICallbackSource callbacks, IContentRepository<ClaimSO> claims)
    {
        _memory = memory ?? throw new ArgumentNullException(nameof(memory));
        _callbacks = callbacks ?? throw new ArgumentNullException(nameof(callbacks));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
    }

    public string GetGreeting(GuardArchetypeSO guard)
    {
        if (guard == null)
        {
            throw new ArgumentNullException(nameof(guard));
        }

        if (!_memory.TryGet(guard.Id, out GuardMemory memory) || string.IsNullOrEmpty(memory.lastClaimId))
        {
            return string.Empty;
        }

        string template = memory.lastGatePassed ? DefaultFooled : DefaultCaught;

        if (_callbacks.TryGet(guard.Id, out CallbackLines lines))
        {
            string custom = memory.lastGatePassed ? lines.FooledLine : lines.CaughtLine;

            if (!string.IsNullOrWhiteSpace(custom))
            {
                template = custom;
            }
        }

        string noun = NounFor(memory.lastClaimId);

        return template
            .Replace("{claim}", noun)
            .Replace("{Claim}", char.ToUpperInvariant(noun[0]) + noun.Substring(1));
    }

    private string NounFor(string claimId)
    {
        if (Nouns.TryGetValue(claimId, out string noun))
        {
            return noun;
        }

        if (_claims.TryGet(claimId, out ClaimSO claim) && !string.IsNullOrWhiteSpace(claim.DisplayName))
        {
            return claim.DisplayName.ToLowerInvariant();
        }

        return "someone";
    }
}