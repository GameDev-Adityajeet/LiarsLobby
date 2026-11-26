using UnityEngine;

[CreateAssetMenu(fileName = "GameBalance", menuName = "Liars Lobby/Game Balance")]
public class GameBalanceSO : ScriptableObject
{
    [Header("Suspicion formula (GDD 6.4)")]
    [SerializeField, Min(0)] private int plausibilityMultiplier = 3;
    [SerializeField, Min(0)] private int weaknessBonus = 25;
    [SerializeField, Min(0)] private int resistancePenalty = 25;
    [SerializeField, Min(0)] private int ledgerContradictionPenalty = 30;
    [SerializeField, Min(0)] private int memoryContradictionPenalty = 20;
    [SerializeField, Min(0)] private int claimReusePenalty = 15;

    [Header("Gate outcome (used from Step 10)")]
    [SerializeField, Min(1)] private int maxAttempts = 2;
    [SerializeField] private int passThreshold = 0;
    [SerializeField] private int caughtThreshold = 100;
    [SerializeField] private int decisionLine = 50;

    public int PlausibilityMultiplier => plausibilityMultiplier;
    public int WeaknessBonus => weaknessBonus;
    public int ResistancePenalty => resistancePenalty;
    public int LedgerContradictionPenalty => ledgerContradictionPenalty;
    public int MemoryContradictionPenalty => memoryContradictionPenalty;
    public int ClaimReusePenalty => claimReusePenalty;

    public int MaxAttempts => maxAttempts;
    public int PassThreshold => passThreshold;
    public int CaughtThreshold => caughtThreshold;
    public int DecisionLine => decisionLine;
}