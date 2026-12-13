using System;

public sealed class FreeTextBudget
{
    public const int DailyLimit = 8;
    public const int MaxBonus = 9;

    private readonly ISaveService _save;
    private readonly ISystemClock _clock;

    public FreeTextBudget(ISaveService save, ISystemClock clock)
    {
        _save = save ?? throw new ArgumentNullException(nameof(save));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
    }

    public int Remaining
    {
        get
        {
            ResetIfNewDay();
            return Math.Max(0, DailyLimit + _save.Data.freeTextBonusToday - _save.Data.freeTextUsedToday);
        }
    }

    public bool HasRemaining => Remaining > 0;

    public bool CanAddBonus
    {
        get
        {
            ResetIfNewDay();
            return _save.Data.freeTextBonusToday < MaxBonus;
        }
    }

    public bool TryConsume()
    {
        ResetIfNewDay();

        if (Remaining <= 0)
        {
            return false;
        }

        _save.Data.freeTextUsedToday++;
        _save.Save();
        return true;
    }

    public int AddBonus(int amount)
    {
        ResetIfNewDay();

        int room = MaxBonus - _save.Data.freeTextBonusToday;
        int added = Math.Max(0, Math.Min(amount, room));

        if (added > 0)
        {
            _save.Data.freeTextBonusToday += added;
            _save.Save();
        }

        return added;
    }

    private void ResetIfNewDay()
    {
        if (_save.Data.freeTextDay != _clock.Today)
        {
            _save.Data.freeTextDay = _clock.Today;
            _save.Data.freeTextUsedToday = 0;
            _save.Data.freeTextBonusToday = 0;
            _save.Save();
        }
    }
}