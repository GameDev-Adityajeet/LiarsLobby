using UnityEngine;

[CreateAssetMenu(fileName = "Tactic_", menuName = "Liars Lobby/Tactic")]
public class TacticSO : ContentDefinitionSO
{
    [SerializeField] private ToneType tone = ToneType.Other;
    [SerializeField, Min(0)] private int requiredRep;
    [SerializeField, Range(-5, 5)] private int plausibilityModifier;
    [SerializeField] private bool clearsGrudges;

    public ToneType Tone => tone;
    public int RequiredRep => requiredRep;
    public int PlausibilityModifier => plausibilityModifier;
    public bool ClearsGrudges => clearsGrudges;
}