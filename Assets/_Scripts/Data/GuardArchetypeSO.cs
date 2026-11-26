using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Guard_", menuName = "Liars Lobby/Guard")]
public class GuardArchetypeSO : ContentDefinitionSO
{
    [Header("Look (plain shapes)")]
    [SerializeField] private GuardShape shape = GuardShape.Square;
    [SerializeField] private Color color = Color.white;

    [Header("Personality")]
    [SerializeField] private List<TraitSO> traits = new List<TraitSO>();
    [SerializeField, TextArea(2, 3)] private string voiceLine;
    [SerializeField, Range(0, 100)] private int baseSuspicion = 50;

    [Header("Lines the guard says")]
    [SerializeField, TextArea(1, 2)] private string greetingLine;
    [SerializeField, TextArea(1, 2)] private string passLine;
    [SerializeField, TextArea(1, 2)] private string caughtLine;

    public GuardShape Shape => shape;
    public Color Color => color;
    public IReadOnlyList<TraitSO> Traits => traits;
    public string VoiceLine => voiceLine;
    public int BaseSuspicion => baseSuspicion;
    public string GreetingLine => greetingLine;
    public string PassLine => passLine;
    public string CaughtLine => caughtLine;

    public bool IsWeakTo(TacticSO tactic, ClaimSO claim)
    {
        foreach (TraitSO trait in traits)
        {
            if (trait != null && trait.IsWeakTo(tactic, claim))
            {
                return true;
            }
        }

        return false;
    }

    public bool Resists(TacticSO tactic, ClaimSO claim)
    {
        foreach (TraitSO trait in traits)
        {
            if (trait != null && trait.Resists(tactic, claim))
            {
                return true;
            }
        }

        return false;
    }
}