using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

public sealed class LieLedger : ILieLedgerReader, ILieLedgerWriter
{
    private readonly HashSet<string> _usedClaimIds = new HashSet<string>();
    private readonly List<string> _usedTags = new List<string>();
    private readonly ReadOnlyCollection<string> _usedTagsView;

    public LieLedger()
    {
        _usedTagsView = _usedTags.AsReadOnly();
    }

    public IReadOnlyList<string> UsedTags => _usedTagsView;
    public string LastTag { get; private set; } = string.Empty;
    public int UsedClaimCount => _usedClaimIds.Count;

    public event Action Changed;

    public bool IsClaimUsed(ClaimSO claim)
    {
        if (claim == null || string.IsNullOrEmpty(claim.Id))
        {
            return false;
        }

        return _usedClaimIds.Contains(claim.Id);
    }

    public bool ContradictsLedger(ClaimSO claim)
    {
        if (claim == null || string.IsNullOrEmpty(claim.LedgerTag) || string.IsNullOrEmpty(LastTag))
        {
            return false;
        }

        return !string.Equals(claim.LedgerTag, LastTag, StringComparison.Ordinal);
    }

    public void Record(ClaimSO claim)
    {
        if (claim == null)
        {
            throw new ArgumentNullException(nameof(claim));
        }

        if (!string.IsNullOrEmpty(claim.Id))
        {
            _usedClaimIds.Add(claim.Id);
        }

        if (!string.IsNullOrEmpty(claim.LedgerTag))
        {
            if (!_usedTags.Contains(claim.LedgerTag))
            {
                _usedTags.Add(claim.LedgerTag);
            }

            LastTag = claim.LedgerTag;
        }

        Changed?.Invoke();
    }

    public void Reset()
    {
        bool hadContent = _usedClaimIds.Count > 0 || _usedTags.Count > 0;

        _usedClaimIds.Clear();
        _usedTags.Clear();
        LastTag = string.Empty;

        if (hadContent)
        {
            Changed?.Invoke();
        }
    }
}