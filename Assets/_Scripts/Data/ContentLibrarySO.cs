using UnityEngine;

[CreateAssetMenu(fileName = "ContentLibrary", menuName = "Liars Lobby/Content Library")]
public class ContentLibrarySO : ScriptableObject
{
    [SerializeField] private ContentRepository<GuardArchetypeSO> guards = new ContentRepository<GuardArchetypeSO>();
    [SerializeField] private ContentRepository<ClaimSO> claims = new ContentRepository<ClaimSO>();
    [SerializeField] private ContentRepository<TacticSO> tactics = new ContentRepository<TacticSO>();
    [SerializeField] private ContentRepository<TraitSO> traits = new ContentRepository<TraitSO>();

    public IContentRepository<GuardArchetypeSO> Guards => guards;
    public IContentRepository<ClaimSO> Claims => claims;
    public IContentRepository<TacticSO> Tactics => tactics;
    public IContentRepository<TraitSO> Traits => traits;

    private void OnValidate()
    {
        guards.ResetCache();
        claims.ResetCache();
        tactics.ResetCache();
        traits.ResetCache();
    }

    [ContextMenu("Validate Library")]
    private void ValidateLibrary()
    {
        int problems = 0;

        problems += guards.Validate("Guards");
        problems += claims.Validate("Claims");
        problems += tactics.Validate("Tactics");
        problems += traits.Validate("Traits");

        foreach (GuardArchetypeSO guard in guards.All)
        {
            if (guard != null && guard.Traits.Count == 0)
            {
                Debug.LogWarning($"Guard '{guard.name}' has no traits.", guard);
                problems++;
            }
        }

        if (problems == 0)
        {
            Debug.Log("Content Library is valid. No problems found.");
        }
        else
        {
            Debug.LogWarning($"Content Library has {problems} problem(s). See the warnings above.");
        }
    }
}