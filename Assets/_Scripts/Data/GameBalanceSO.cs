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

    [Header("Gate outcome")]
    [SerializeField, Min(1)] private int maxAttempts = 2;
    [SerializeField] private int passThreshold = 0;
    [SerializeField] private int caughtThreshold = 100;
    [SerializeField] private int decisionLine = 50;

    [Header("Run rules")]
    [SerializeField, Min(1)] private int maxStrikes = 3;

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

    public int MaxStrikes => maxStrikes;
    
    
    [Header("Think timer")]
    [SerializeField, Min(1f)] private float thinkTimeSeconds = 60f;
    [SerializeField, Min(0f)] private float lowTimeSeconds = 10f;

    public float ThinkTimeSeconds => thinkTimeSeconds;
    public float LowTimeSeconds => lowTimeSeconds;
    
    [Header("Run rewards")]
    [SerializeField, Min(0)] private int repPerPass = 10;
    [SerializeField, Min(0)] private int favorsPerPass = 10;
    [SerializeField, Min(0)] private int vaultBonusRep = 15;
    [SerializeField, Min(0)] private int vaultBonusFavors = 20;

    public int RepPerPass => repPerPass;
    public int FavorsPerPass => favorsPerPass;
    public int VaultBonusRep => vaultBonusRep;
    public int VaultBonusFavors => vaultBonusFavors;
    
    [Header("Guard memory (GDD 7.2)")]
    [SerializeField, Min(0)] private int embarrassedPenalty = 5;
    [SerializeField, Min(0)] private int respectBribeBonus = 10;
    [SerializeField, Min(0)] private int respectFlatteryPenalty = 10;
    [SerializeField, Range(0, 50)] private int tacticRepeatDecayPercent = 10;
    [SerializeField, Min(1)] private int maxTacticRepeats = 3;

    public int EmbarrassedPenalty => embarrassedPenalty;
    public int RespectBribeBonus => respectBribeBonus;
    public int RespectFlatteryPenalty => respectFlatteryPenalty;
    public int TacticRepeatDecayPercent => tacticRepeatDecayPercent;
    public int MaxTacticRepeats => maxTacticRepeats;
}