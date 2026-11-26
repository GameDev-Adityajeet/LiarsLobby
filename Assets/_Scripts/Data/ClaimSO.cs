using UnityEngine;

[CreateAssetMenu(fileName = "Claim_", menuName = "Liars Lobby/Claim")]
public class ClaimSO : ContentDefinitionSO
{
    [SerializeField] private string spokenLine;
    [SerializeField] private string ledgerTag;
    [SerializeField, Min(0)] private int requiredRep;

    public string SpokenLine => spokenLine;
    public string LedgerTag => ledgerTag;
    public int RequiredRep => requiredRep;
}