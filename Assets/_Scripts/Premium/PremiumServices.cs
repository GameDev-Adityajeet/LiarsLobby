using System;

public interface IRewardedAdService
{
    bool IsAvailable { get; }
    void Show(Action<bool> onFinished);
}

public sealed class StubRewardedAdService : IRewardedAdService
{
    public bool IsAvailable => true;

    public void Show(Action<bool> onFinished)
    {
        if (onFinished != null)
        {
            onFinished(true);
        }
    }
}

public enum PurchaseOutcome
{
    Purchased,
    NotAvailable
}

public interface IPurchaseService
{
    bool IsAvailable { get; }
    PurchaseOutcome TryPurchase(string productId);
}

public sealed class StubPurchaseService : IPurchaseService
{
    public bool IsAvailable => false;
    public int Attempts { get; private set; }

    public PurchaseOutcome TryPurchase(string productId)
    {
        Attempts++;
        return PurchaseOutcome.NotAvailable;
    }
}

public sealed class PremiumService
{
    public const int LinesPerAd = 3;

    private readonly IRewardedAdService _ads;
    private readonly IPurchaseService _purchases;
    private readonly FreeTextBudget _budget;

    public PremiumService(IRewardedAdService ads, IPurchaseService purchases, FreeTextBudget budget)
    {
        _ads = ads ?? throw new ArgumentNullException(nameof(ads));
        _purchases = purchases ?? throw new ArgumentNullException(nameof(purchases));
        _budget = budget ?? throw new ArgumentNullException(nameof(budget));
    }

    public bool CanWatchAd => _ads.IsAvailable && _budget.CanAddBonus;

    public bool TryWatchAd(Action<bool> onFinished)
    {
        if (!CanWatchAd)
        {
            return false;
        }

        _ads.Show(finished =>
        {
            bool granted = finished && _budget.AddBonus(LinesPerAd) > 0;

            if (onFinished != null)
            {
                onFinished(granted);
            }
        });

        return true;
    }

    public PurchaseOutcome TryBuyPass(string productId)
    {
        return _purchases.TryPurchase(productId);
    }
}