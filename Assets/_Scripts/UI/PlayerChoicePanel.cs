using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerChoicePanel : MonoBehaviour
{
    [SerializeField] private ChipGroup claimGroup;
    [SerializeField] private ChipGroup tacticGroup;
    [SerializeField] private Button lieButton;

    private bool _interactable = true;

    public bool CanSubmit => _interactable && claimGroup.HasSelection && tacticGroup.HasSelection;

    public event Action<PlayerChoice> Submitted;

    private void Awake()
    {
        if (claimGroup == null || tacticGroup == null || lieButton == null)
        {
            Debug.LogError("PlayerChoicePanel is missing a reference.", this);
            return;
        }

        claimGroup.SelectionChanged += OnSelectionChanged;
        tacticGroup.SelectionChanged += OnSelectionChanged;
        lieButton.onClick.AddListener(OnLieClicked);

        RefreshLieButton();
    }

    private void OnDestroy()
    {
        if (claimGroup != null)
        {
            claimGroup.SelectionChanged -= OnSelectionChanged;
        }

        if (tacticGroup != null)
        {
            tacticGroup.SelectionChanged -= OnSelectionChanged;
        }

        if (lieButton != null)
        {
            lieButton.onClick.RemoveListener(OnLieClicked);
        }
    }

    public void ShowClaims(IReadOnlyList<ChipOption> options)
    {
        claimGroup.SetOptions(options);
    }

    public void ShowTactics(IReadOnlyList<ChipOption> options)
    {
        tacticGroup.SetOptions(options);
    }

    public void SetInteractable(bool interactable)
    {
        _interactable = interactable;
        claimGroup.SetInteractable(interactable);
        tacticGroup.SetInteractable(interactable);
        RefreshLieButton();
    }

    public void ResetSelection()
    {
        claimGroup.ClearSelection();
        tacticGroup.ClearSelection();
    }

    private void OnSelectionChanged(string id)
    {
        RefreshLieButton();
    }

    private void OnLieClicked()
    {
        if (!CanSubmit)
        {
            return;
        }

        Submitted?.Invoke(new PlayerChoice(claimGroup.SelectedId, tacticGroup.SelectedId));
    }

    private void RefreshLieButton()
    {
        lieButton.interactable = CanSubmit;
    }
}