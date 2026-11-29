using System;
using System.Collections.Generic;

public interface IStoreEffect
{
    void Apply(SaveData data);
}

public sealed class AddRepEffect : IStoreEffect
{
    private readonly int _amount;

    public AddRepEffect(int amount)
    {
        if (amount < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "The amount must be at least one.");
        }

        _amount = amount;
    }

    public void Apply(SaveData data)
    {
        if (data == null)
        {
            throw new ArgumentNullException(nameof(data));
        }

        long total = (long)data.rep + _amount;
        data.rep = total > SaveData.MaxCounter ? SaveData.MaxCounter : (int)total;
    }
}

public sealed class ClearMemoriesEffect : IStoreEffect
{
    public void Apply(SaveData data)
    {
        if (data == null)
        {
            throw new ArgumentNullException(nameof(data));
        }

        if (data.guardMemories != null)
        {
            data.guardMemories.Clear();
        }
    }
}

public sealed class StoreItem
{
    public string Id { get; }
    public string Name { get; }
    public string Description { get; }
    public int Price { get; }
    public IStoreEffect Effect { get; }

    public StoreItem(string id, string name, string description, int price, IStoreEffect effect)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("An item id is required.", nameof(id));
        }

        if (price < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "The price must be at least one Favor.");
        }

        Id = id;
        Name = name ?? string.Empty;
        Description = description ?? string.Empty;
        Price = price;
        Effect = effect ?? throw new ArgumentNullException(nameof(effect));
    }
}

public interface IStoreCatalog
{
    IReadOnlyList<StoreItem> Items { get; }
    bool TryGet(string id, out StoreItem item);
}

public sealed class StoreCatalog : IStoreCatalog
{
    private readonly List<StoreItem> _items = new List<StoreItem>();
    private readonly Dictionary<string, StoreItem> _byId = new Dictionary<string, StoreItem>();

    public IReadOnlyList<StoreItem> Items => _items;

    public StoreCatalog(IEnumerable<StoreItem> items)
    {
        if (items == null)
        {
            throw new ArgumentNullException(nameof(items));
        }

        foreach (StoreItem item in items)
        {
            if (item == null)
            {
                throw new ArgumentException("The store list contains an empty entry.", nameof(items));
            }

            if (_byId.ContainsKey(item.Id))
            {
                throw new ArgumentException("Duplicate item id '" + item.Id + "'.", nameof(items));
            }

            _byId.Add(item.Id, item);
            _items.Add(item);
        }
    }

    public bool TryGet(string id, out StoreItem item)
    {
        if (string.IsNullOrEmpty(id))
        {
            item = null;
            return false;
        }

        return _byId.TryGetValue(id, out item);
    }

    public static StoreCatalog CreateDefault()
    {
        return new StoreCatalog(new List<StoreItem>
        {
            new StoreItem("rep_small", "Rep Pack", "+25 Rep. Unlocks chips sooner.", 50, new AddRepEffect(25)),
            new StoreItem("rep_large", "Big Rep Pack", "+75 Rep. A big step up.", 120, new AddRepEffect(75)),
            new StoreItem("clean_slate", "Clean Slate", "Every guard forgets you. All grudges gone.", 40, new ClearMemoriesEffect())
        });
    }
}

public enum PurchaseResult
{
    Success,
    NotEnoughFavors,
    UnknownItem
}

public sealed class StoreService
{
    private readonly ISaveService _save;
    private readonly IStoreCatalog _catalog;

    public int Favors => _save.Data.favors;
    public int Rep => _save.Data.rep;
    public IReadOnlyList<StoreItem> Items => _catalog.Items;

    public StoreService(ISaveService save, IStoreCatalog catalog)
    {
        _save = save ?? throw new ArgumentNullException(nameof(save));
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
    }

    public PurchaseResult TryBuy(string itemId)
    {
        if (!_catalog.TryGet(itemId, out StoreItem item))
        {
            return PurchaseResult.UnknownItem;
        }

        SaveData data = _save.Data;

        if (data.favors < item.Price)
        {
            return PurchaseResult.NotEnoughFavors;
        }

        data.favors -= item.Price;
        item.Effect.Apply(data);
        _save.Save();

        return PurchaseResult.Success;
    }
}