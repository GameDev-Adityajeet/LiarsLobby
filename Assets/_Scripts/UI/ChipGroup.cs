using System;
using System.Collections.Generic;
using UnityEngine;

public class ChipGroup : MonoBehaviour
{
    [SerializeField] private RectTransform container;
    [SerializeField] private ChipView chipPrefab;

    private readonly List<ChipView> _chips = new List<ChipView>();
    private bool _interactable = true;

    public string SelectedId { get; private set; }
    public bool HasSelection => !string.IsNullOrEmpty(SelectedId);
    public int ChipCount => _chips.Count;

    public event Action<string> SelectionChanged;

    private void Reset()
    {
        container = GetComponent<RectTransform>();
    }

    public void SetOptions(IReadOnlyList<ChipOption> options)
    {
        if (container == null || chipPrefab == null)
        {
            Debug.LogError("ChipGroup needs a Container and a Chip Prefab.", this);
            return;
        }

        bool hadSelection = HasSelection;

        ClearChips();
        SelectedId = null;

        if (options != null)
        {
            HashSet<string> usedIds = new HashSet<string>();

            foreach (ChipOption option in options)
            {
                if (string.IsNullOrEmpty(option.Id) || !usedIds.Add(option.Id))
                {
                    Debug.LogWarning("ChipGroup skipped an option with a missing or duplicate id.", this);
                    continue;
                }

                CreateChip(option);
            }
        }

        if (hadSelection)
        {
            SelectionChanged?.Invoke(null);
        }
    }

    public bool Select(string id)
    {
        ChipView target = FindChip(id);

        if (target == null || target.IsLocked)
        {
            return false;
        }

        if (SelectedId == id)
        {
            return true;
        }

        SelectedId = id;
        RefreshSelectionVisuals();
        SelectionChanged?.Invoke(SelectedId);
        return true;
    }

    public void ClearSelection()
    {
        if (!HasSelection)
        {
            return;
        }

        SelectedId = null;
        RefreshSelectionVisuals();
        SelectionChanged?.Invoke(null);
    }

    public void SetInteractable(bool interactable)
    {
        _interactable = interactable;

        foreach (ChipView chip in _chips)
        {
            chip.SetInteractable(interactable);
        }
    }

    private void CreateChip(ChipOption option)
    {
        ChipView chip = Instantiate(chipPrefab, container);
        chip.name = "Chip_" + option.Id;
        chip.Bind(option);
        chip.SetInteractable(_interactable);
        chip.Clicked += OnChipClicked;
        _chips.Add(chip);
    }

    private void OnChipClicked(ChipView chip)
    {
        if (chip.IsLocked)
        {
            return;
        }

        Select(chip.Id);
    }

    private void RefreshSelectionVisuals()
    {
        foreach (ChipView chip in _chips)
        {
            chip.SetSelected(chip.Id == SelectedId);
        }
    }

    private ChipView FindChip(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return null;
        }

        foreach (ChipView chip in _chips)
        {
            if (chip.Id == id)
            {
                return chip;
            }
        }

        return null;
    }

    private void ClearChips()
    {
        foreach (ChipView chip in _chips)
        {
            if (chip == null)
            {
                continue;
            }

            chip.Clicked -= OnChipClicked;
            chip.gameObject.SetActive(false);
            Destroy(chip.gameObject);
        }

        _chips.Clear();
    }
}