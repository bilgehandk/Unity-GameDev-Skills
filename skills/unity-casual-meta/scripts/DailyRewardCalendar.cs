using System;

/// <summary>Current UTC time. Production uses <see cref="SystemClock"/>; tests use a fake that moves freely.</summary>
public interface IClock { DateTime UtcNow { get; } }

public sealed class SystemClock : IClock { public DateTime UtcNow => DateTime.UtcNow; }

/// <summary>
/// Daily reward calendar. Plain C#: store <see cref="State"/> inside your save data and test it with a fake clock.
/// Rules: one claim per reward day; reward days start at UTC + the offset captured at first launch, so travel
/// and time-zone changes don't add days; moving the clock back blocks claims without losing the streak;
/// missing more than <see cref="GraceDays"/> days restarts the streak at day 1.
/// </summary>
public sealed class DailyRewardCalendar
{
    [Serializable]
    public sealed class State
    {
        public long resetOffsetTicks;       // local UTC offset at first launch
        public long lastClaimUtcTicks;      // 0 = never claimed
        public int streak;                  // consecutive claims, 0 = none yet
        public bool initialized;
    }

    public enum Status { Available, AlreadyClaimed, ClockMovedBack }

    public int CycleLength { get; }
    public int GraceDays { get; }
    public State Data { get; }

    readonly IClock clock;

    public DailyRewardCalendar(State state, IClock clock, int cycleLength = 7, int graceDays = 1)
    {
        Data = state ?? throw new ArgumentNullException(nameof(state));
        this.clock = clock ?? throw new ArgumentNullException(nameof(clock));
        CycleLength = Math.Max(1, cycleLength);
        GraceDays = Math.Max(0, graceDays);
        if (!Data.initialized)
        {
            Data.resetOffsetTicks = TimeZoneInfo.Local.GetUtcOffset(clock.UtcNow).Ticks;
            Data.initialized = true;
        }
    }

    DateTime RewardDay(DateTime utc) => (utc + TimeSpan.FromTicks(Data.resetOffsetTicks)).Date;

    public Status GetStatus()
    {
        if (Data.lastClaimUtcTicks == 0) return Status.Available;
        var now = clock.UtcNow;
        var last = new DateTime(Data.lastClaimUtcTicks, DateTimeKind.Utc);
        if (now < last) return Status.ClockMovedBack;
        return RewardDay(now) > RewardDay(last) ? Status.Available : Status.AlreadyClaimed;
    }

    /// <summary>The 1-based day in the cycle that the next claim gives, accounting for missed days.</summary>
    public int NextRewardDay()
    {
        int streak = StreakAfterGap();
        return streak % CycleLength + 1;
    }

    /// <summary>When the next claim opens, in UTC. Null if a claim is available now.</summary>
    public DateTime? NextClaimUtc()
    {
        var status = GetStatus();
        if (status == Status.Available) return null;
        var last = new DateTime(Data.lastClaimUtcTicks, DateTimeKind.Utc);
        if (status == Status.ClockMovedBack) return last;
        return RewardDay(last).AddDays(1) - TimeSpan.FromTicks(Data.resetOffsetTicks);
    }

    /// <summary>Claims today's reward. Returns the 1-based cycle day claimed, or 0 if no claim is available.</summary>
    public int Claim()
    {
        if (GetStatus() != Status.Available) return 0;
        int day = NextRewardDay();
        Data.streak = StreakAfterGap() + 1;
        Data.lastClaimUtcTicks = clock.UtcNow.Ticks;
        return day;
    }

    int StreakAfterGap()
    {
        if (Data.lastClaimUtcTicks == 0) return 0;
        var last = new DateTime(Data.lastClaimUtcTicks, DateTimeKind.Utc);
        var now = clock.UtcNow;
        if (now < last) return Data.streak;
        int missed = (int)(RewardDay(now) - RewardDay(last)).TotalDays - 1;
        return missed > GraceDays ? 0 : Data.streak;
    }
}
