using UnityEngine;

[CreateAssetMenu(fileName = "Tactic_", menuName = "Liars Lobby/Tactic")]
public class TacticSO : ContentDefinitionSO
{
    [SerializeField] private ToneType tone = ToneType.Other;
    [SerializeField, Min(0)] private int requiredRep;

    public ToneType Tone => tone;
    public int RequiredRep => requiredRep;
}