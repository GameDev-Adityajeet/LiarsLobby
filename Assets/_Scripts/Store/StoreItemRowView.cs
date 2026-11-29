using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StoreItemRowView : MonoBehaviour
{
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private Button buyButton;
    [SerializeField] private TMP_Text buyLabel;

    private string _itemId;

    public int Price { get; private set; }

    public event Action<string> BuyRequested;

    private void Awake()
    {
        if (buyButton != null)
        {
            buyButton.onClick.AddListener(OnBuyClicked);
        }
    }

    private void OnDestroy()
    {
        if (buyButton != null)
        {
            buyButton.onClick.RemoveListener(OnBuyClicked);
        }
    }

    public void Bind(StoreItem item)
    {
        if (item == null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        if (nameText == null || descriptionText == null || buyButton == null || buyLabel == null)
        {
            Debug.LogError("StoreItemRowView is missing a reference. Check all four slots.", this);
            return;
        }

        _itemId = item.Id;
        Price = item.Price;

        nameText.text = item.Name;
        descriptionText.text = item.Description;
        buyLabel.text = "BUY  -  " + item.Price + " Favors";
    }

    public void SetAffordable(bool affordable)
    {
        if (buyButton != null)
        {
            buyButton.interactable = affordable;
        }
    }

    private void OnBuyClicked()
    {
        BuyRequested?.Invoke(_itemId);
    }
}