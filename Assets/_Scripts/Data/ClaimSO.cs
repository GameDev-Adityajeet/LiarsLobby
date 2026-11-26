using UnityEngine;

[CreateAssetMenu(fileName = "Claim_", menuName = "Liars Lobby/Claim")]
public class ClaimSO : ContentDefinitionSO
{
    [SerializeField] private string spokenLine;
    [SerializeField] private string ledgerTag;
    [SerializeField, Min(0)] private int requiredRep;
    [SerializeField, Range(0, 10)] private int basePlausibility = 5;

    public string SpokenLine => spokenLine;
    public string LedgerTag => ledgerTag;
    public int RequiredRep => requiredRep;
    public int BasePlausibility => basePlausibility;
}