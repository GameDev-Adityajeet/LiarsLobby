using UnityEngine;

public class StoreBootstrap : MonoBehaviour
{
    [SerializeField] private StoreView storeView;

    private StoreService _store;

    private void Start()
    {
        if (storeView == null)
        {
            Debug.LogError("StoreBootstrap is missing the Store View reference.", this);
            return;
        }

        ISaveService save = new SaveService(new PlayerPrefsSaveStorage(), new JsonSaveSerializer(), SaveKeys.PlayerSave);
        save.Load();

        _store = new StoreService(save, StoreCatalog.CreateDefault());

        storeView.Build(_store.Items);
        storeView.BuyRequested += OnBuyRequested;
        storeView.Refresh(_store.Favors, _store.Rep, "Spend your Favors.");
    }

    private void OnDestroy()
    {
        if (storeView != null)
        {
            storeView.BuyRequested -= OnBuyRequested;
        }
    }

    private void OnBuyRequested(string itemId)
    {
        PurchaseResult result = _store.TryBuy(itemId);

        string message = "That item does not exist.";

        if (result == PurchaseResult.Success)
        {
            message = "Purchased!";
        }
        else if (result == PurchaseResult.NotEnoughFavors)
        {
            message = "Not enough Favors.";
        }

        storeView.Refresh(_store.Favors, _store.Rep, message);

        Debug.Log("STORE | " + itemId + " | " + result + " | Favors " + _store.Favors + " | Rep " + _store.Rep);
    }
}