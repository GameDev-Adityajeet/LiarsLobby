using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChipView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Button button;
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text label;

    [Header("Chip colors")]
    [SerializeField] private Color normalColor = new Color32(0x3A, 0x35, 0x50, 0xFF);
    [SerializeField] private Color selectedColor = new Color32(0xF2, 0xA9, 0x3B, 0xFF);
    [SerializeField] private Color lockedColor = new Color32(0x24, 0x21, 0x30, 0xFF);

    [Header("Text colors")]
    [SerializeField] private Color normalTextColor = new Color32(0xF5, 0xF0, 0xE6, 0xFF);
    [SerializeField] private Color selectedTextColor = new Color32(0x14, 0x12, 0x1C, 0xFF);
    [SerializeField] private Color lockedTextColor = new Color32(0x6F, 0x6A, 0x80, 0xFF);

    private bool _groupInteractable = true;

    public string Id { get; private set; }
    public bool IsLocked { get; private set; }
    public bool IsSelected { get; private set; }

    public event Action<ChipView> Clicked;

    private void Reset()
    {
        button = GetComponent<Button>();
        background = GetComponent<Image>();
        label = GetComponentInChildren<TMP_Text>();
    }

    private void Awake()
    {
        if (button == null || background == null || label == null)
        {
            Debug.LogError("ChipView is missing a reference. Check Button, Background and Label.", this);
            return;
        }

        button.onClick.AddListener(OnButtonClicked);
    }

    private void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(OnButtonClicked);
        }
    }

    public void Bind(ChipOption option)
    {
        Id = option.Id;
        IsLocked = option.IsLocked;
        IsSelected = false;

        string text = option.Label;

        if (option.IsLocked && !string.IsNullOrEmpty(option.LockedHint))
        {
            text += "\n<size=60%>" + option.LockedHint + "</size>";
        }

        label.text = text;
        Refresh();
    }

    public void SetSelected(bool selected)
    {
        IsSelected = selected;
        Refresh();
    }

    public void SetInteractable(bool interactable)
    {
        _groupInteractable = interactable;
        Refresh();
    }

    private void OnButtonClicked()
    {
        Clicked?.Invoke(this);
    }

    private void Refresh()
    {
        button.interactable = !IsLocked && _groupInteractable;

        if (IsLocked)
        {
            background.color = lockedColor;
            label.color = lockedTextColor;
        }
        else if (IsSelected)
        {
            background.color = selectedColor;
            label.color = selectedTextColor;
        }
        else
        {
            background.color = normalColor;
            label.color = normalTextColor;
        }
    }
}