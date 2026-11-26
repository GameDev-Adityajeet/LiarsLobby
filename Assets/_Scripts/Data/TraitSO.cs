using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Trait_", menuName = "Liars Lobby/Trait")]
public class TraitSO : ContentDefinitionSO
{
    [Header("Weakness (helps the player)")]
    [SerializeField] private List<TacticSO> weakTactics = new List<TacticSO>();
    [SerializeField] private List<ClaimSO> weakClaims = new List<ClaimSO>();

    [Header("Resistance (backfires on the player)")]
    [SerializeField] private List<TacticSO> resistedTactics = new List<TacticSO>();
    [SerializeField] private List<ClaimSO> resistedClaims = new List<ClaimSO>();

    [Header("Tell (what the player sees)")]
    [SerializeField] private TellType tellType;
    [SerializeField] private string tellDescription;
    [SerializeField] private List<string> tellBarks = new List<string>();

    public TellType Tell => tellType;
    public string TellDescription => tellDescription;
    public IReadOnlyList<string> TellBarks => tellBarks;

    public bool IsWeakTo(TacticSO tactic, ClaimSO claim)
    {
        return ListContains(weakTactics, tactic) || ListContains(weakClaims, claim);
    }

    public bool Resists(TacticSO tactic, ClaimSO claim)
    {
        return ListContains(resistedTactics, tactic) || ListContains(resistedClaims, claim);
    }

    private static bool ListContains<T>(List<T> list, T item) where T : ScriptableObject
    {
        return item != null && list.Contains(item);
    }
}