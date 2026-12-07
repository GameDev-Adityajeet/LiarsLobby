using System;

public sealed class FreeTextBudget
{
    public const int DailyLimit = 8;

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
            return Math.Max(0, DailyLimit - _save.Data.freeTextUsedToday);
        }
    }

    public bool HasRemaining => Remaining > 0;

    public bool TryConsume()
    {
        ResetIfNewDay();

        if (_save.Data.freeTextUsedToday >= DailyLimit)
        {
            return false;
        }

        _save.Data.freeTextUsedToday++;
        _save.Save();
        return true;
    }

    private void ResetIfNewDay()
    {
        if (_save.Data.freeTextDay != _clock.Today)
        {
            _save.Data.freeTextDay = _clock.Today;
            _save.Data.freeTextUsedToday = 0;
            _save.Save();
        }
    }
}