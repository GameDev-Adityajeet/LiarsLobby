using System;
using System.Collections.Generic;

public interface IEventSink
{
    void Write(AnalyticsEvent analyticsEvent);
}

public sealed class EventLogger
{
    public const int RecentCapacity = 50;

    private readonly List<IEventSink> _sinks = new List<IEventSink>();
    private readonly Func<long> _now;
    private readonly Queue<AnalyticsEvent> _recent = new Queue<AnalyticsEvent>();

    public int Count { get; private set; }
    public IReadOnlyCollection<AnalyticsEvent> Recent => _recent;

    public EventLogger(IEnumerable<IEventSink> sinks, Func<long> now = null)
    {
        if (sinks == null)
        {
            throw new ArgumentNullException(nameof(sinks));
        }

        foreach (IEventSink sink in sinks)
        {
            if (sink == null)
            {
                throw new ArgumentException("A sink cannot be null.", nameof(sinks));
            }

            _sinks.Add(sink);
        }

        _now = now ?? (() => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
    }

    public void Log(AnalyticsEvent analyticsEvent)
    {
        if (analyticsEvent == null)
        {
            throw new ArgumentNullException(nameof(analyticsEvent));
        }

        AnalyticsEvent stamped = analyticsEvent.WithTimestamp(_now());

        Count++;
        _recent.Enqueue(stamped);

        while (_recent.Count > RecentCapacity)
        {
            _recent.Dequeue();
        }

        foreach (IEventSink sink in _sinks)
        {
            try
            {
                sink.Write(stamped);
            }
            catch (Exception)
            {
                // Analytics must never break the game.
            }
        }
    }
}