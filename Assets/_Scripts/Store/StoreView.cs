using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StoreView : MonoBehaviour
{
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private RectTransform itemsContainer;
    [SerializeField] private StoreItemRowView rowPrefab;

    private readonly List<StoreItemRowView> _rows = new List<StoreItemRowView>();

    public event Action<string> BuyRequested;

    private void OnDestroy()
    {
        foreach (StoreItemRowView row in _rows)
        {
            if (row != null)
            {
                row.BuyRequested -= OnRowBuyRequested;
            }
        }
    }

    public void Build(IReadOnlyList<StoreItem> items)
    {
        if (items == null)
        {
            throw new ArgumentNullException(nameof(items));
        }

        if (itemsContainer == null || rowPrefab == null)
        {
            Debug.LogError("StoreView is missing a reference. Check Items Container and Row Prefab.", this);
            return;
        }

        foreach (StoreItemRowView old in _rows)
        {
            if (old != null)
            {
                old.BuyRequested -= OnRowBuyRequested;
                old.gameObject.SetActive(false);
                Destroy(old.gameObject);
            }
        }

        _rows.Clear();

        foreach (StoreItem item in items)
        {
            StoreItemRowView row = Instantiate(rowPrefab, itemsContainer);
            row.Bind(item);
            row.BuyRequested += OnRowBuyRequested;
            _rows.Add(row);
        }
    }

    public void Refresh(int favors, int rep, string message)
    {
        if (balanceText == null || messageText == null)
        {
            Debug.LogError("StoreView is missing a reference. Check Balance Text and Message Text.", this);
            return;
        }

        balanceText.text = "Favors " + favors + "     Rep " + rep;
        messageText.text = message ?? string.Empty;

        foreach (StoreItemRowView row in _rows)
        {
            row.SetAffordable(favors >= row.Price);
        }
    }

    private void OnRowBuyRequested(string itemId)
    {
        BuyRequested?.Invoke(itemId);
    }
}