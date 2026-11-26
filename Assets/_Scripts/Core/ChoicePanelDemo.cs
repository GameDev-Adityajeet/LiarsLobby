using System.Collections;
using UnityEngine;

public class ChoicePanelDemo : MonoBehaviour
{
    [SerializeField] private ContentLibrarySO library;
    [SerializeField] private PlayerChoicePanel panel;
    [SerializeField] private int testRep = 0;

    private void Start()
    {
        panel.ShowClaims(ChipOptionFactory.FromClaims(library.Claims.All, testRep));
        panel.ShowTactics(ChipOptionFactory.FromTactics(library.Tactics.All, testRep));
        panel.Submitted += OnSubmitted;
    }

    private void OnDestroy()
    {
        if (panel != null)
        {
            panel.Submitted -= OnSubmitted;
        }
    }

    private void OnSubmitted(PlayerChoice choice)
    {
        ClaimSO claim = library.Claims.Get(choice.ClaimId);
        TacticSO tactic = library.Tactics.Get(choice.TacticId);

        Debug.Log("PLAYER CHOSE: " + claim.DisplayName + " + " + tactic.DisplayName);

        StartCoroutine(PretendToThink());
    }

    private IEnumerator PretendToThink()
    {
        panel.SetInteractable(false);
        yield return new WaitForSeconds(1f);
        panel.SetInteractable(true);
        panel.ResetSelection();
    }
}