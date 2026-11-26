public readonly struct PlayerChoice
{
    public string ClaimId { get; }
    public string TacticId { get; }

    public PlayerChoice(string claimId, string tacticId)
    {
        ClaimId = claimId;
        TacticId = tacticId;
    }
}