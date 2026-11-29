using System;

public sealed class DailyStatus
{
    public bool IsAvailable { get; }
    public int Streak { get; }
    public int BestStreak { get; }
    public bool StreakAtRisk { get; }
    public int RewardFavors { get; }

    public DailyStatus(bool isAvailable, int streak, int bestStreak, bool streakAtRisk, int rewardFavors)
    {
        IsAvailable = isAvailable;
        Streak = streak;
        BestStreak = bestStreak;
        StreakAtRisk = streakAtRisk;
        RewardFavors = rewardFavors;
    }
}

public sealed class DailyCompletion
{
    public int Streak { get; }
    public int FavorsAwarded { get; }

    public DailyCompletion(int streak, int favorsAwarded)
    {
        Streak = streak;
        FavorsAwarded = favorsAwarded;
    }
}

public static class DailyRules
{
    public const int BaseFavors = 20;
    public const int FavorsPerStreakDay = 5;
    public const int MaxStreakBonusDays = 6;

    public static int FavorsForStreak(int streak)
    {
        int days = Math.Max(0, Math.Min(streak - 1, MaxStreakBonusDays));
        return BaseFavors + FavorsPerStreakDay * days;
    }
}

public static class DailySeed
{
    public static int ForDay(int day)
    {
        return StableHash.Compute("liars-lobby-daily|" + day);
    }
}

public sealed class DailyService
{
    private readonly ISaveService _save;
    private readonly ISystemClock _clock;

    public int Today => _clock.Today;
    public int TodaySeed => DailySeed.ForDay(Today);
    public bool IsAvailable => _save.Data.lastDailyDay < Today;

    public DailyService(ISaveService save, ISystemClock clock)
    {
        _save = save ?? throw new ArgumentNullException(nameof(save));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
    }

    public DailyStatus GetStatus()
    {
        SaveData data = _save.Data;
        int today = Today;

        bool played = data.lastDailyDay == today;
        bool continuing = data.lastDailyDay == today - 1;
        bool available = data.lastDailyDay < today;

        int streak = played || continuing ? data.dailyStreak : 0;
        bool atRisk = available && continuing && streak > 0;
        int reward = available ? DailyRules.FavorsForStreak(continuing ? data.dailyStreak + 1 : 1) : 0;

        return new DailyStatus(available, streak, data.bestDailyStreak, atRisk, reward);
    }

    public DailyCompletion Complete(RunSession run)
    {
        if (run == null)
        {
            throw new ArgumentNullException(nameof(run));
        }

        if (run.Status != RunStatus.Completed)
        {
            throw new InvalidOperationException("The run is not over yet.");
        }

        if (!IsAvailable)
        {
            return null;
        }

        SaveData data = _save.Data;
        int today = Today;

        int streak = data.lastDailyDay == today - 1 ? data.dailyStreak + 1 : 1;
        streak = Math.Min(streak, SaveData.MaxCounter);

        int favors = DailyRules.FavorsForStreak(streak);

        data.lastDailyDay = today;
        data.dailyStreak = streak;
        data.bestDailyStreak = Math.Max(data.bestDailyStreak, streak);

        long total = (long)data.favors + favors;
        data.favors = total > SaveData.MaxCounter ? SaveData.MaxCounter : (int)total;

        _save.Save();

        return new DailyCompletion(streak, favors);
    }
}