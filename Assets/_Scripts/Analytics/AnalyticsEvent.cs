using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

public sealed class AnalyticsEvent
{
    public const int MaxValueLength = 100;

    public string Name { get; }
    public long TimestampMs { get; }
    public IReadOnlyList<KeyValuePair<string, object>> Properties { get; }

    public AnalyticsEvent(string name, IEnumerable<KeyValuePair<string, object>> properties, long timestampMs = 0)
    {
        if (!IsValidName(name))
        {
            throw new ArgumentException("Event names use lowercase letters, digits and underscores.", nameof(name));
        }

        List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();

        if (properties != null)
        {
            foreach (KeyValuePair<string, object> property in properties)
            {
                if (!IsValidName(property.Key))
                {
                    throw new ArgumentException("Bad property name '" + property.Key + "'.", nameof(properties));
                }

                list.Add(new KeyValuePair<string, object>(property.Key, Normalize(property.Value)));
            }
        }

        Name = name;
        TimestampMs = timestampMs;
        Properties = list;
    }

    public AnalyticsEvent WithTimestamp(long timestampMs)
    {
        return new AnalyticsEvent(Name, Properties, timestampMs);
    }

    public string ToJsonLine()
    {
        StringBuilder json = new StringBuilder();
        json.Append("{\"t\":").Append(TimestampMs.ToString(CultureInfo.InvariantCulture));
        json.Append(",\"e\":\"").Append(Escape(Name)).Append("\",\"p\":{");

        for (int i = 0; i < Properties.Count; i++)
        {
            if (i > 0)
            {
                json.Append(',');
            }

            json.Append('"').Append(Escape(Properties[i].Key)).Append("\":").Append(ValueToJson(Properties[i].Value));
        }

        json.Append("}}");
        return json.ToString();
    }

    private static bool IsValidName(string name)
    {
        if (string.IsNullOrEmpty(name) || name.Length > 40)
        {
            return false;
        }

        foreach (char c in name)
        {
            bool ok = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '_';

            if (!ok)
            {
                return false;
            }
        }

        return true;
    }

    private static object Normalize(object value)
    {
        if (value == null)
        {
            return string.Empty;
        }

        if (value is bool || value is int || value is long || value is float || value is double)
        {
            return value;
        }

        string text = value.ToString();
        return text.Length > MaxValueLength ? text.Substring(0, MaxValueLength) : text;
    }

    private static string ValueToJson(object value)
    {
        if (value is bool)
        {
            return (bool)value ? "true" : "false";
        }

        if (value is int || value is long)
        {
            return Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        if (value is float || value is double)
        {
            double number = Convert.ToDouble(value, CultureInfo.InvariantCulture);

            if (double.IsNaN(number) || double.IsInfinity(number))
            {
                return "null";
            }

            return number.ToString("0.###", CultureInfo.InvariantCulture);
        }

        return "\"" + Escape((string)value) + "\"";
    }

    private static string Escape(string text)
    {
        StringBuilder builder = new StringBuilder(text.Length + 2);

        foreach (char c in text)
        {
            switch (c)
            {
                case '"': builder.Append("\\\""); break;
                case '\\': builder.Append("\\\\"); break;
                case '\n': builder.Append("\\n"); break;
                case '\r': builder.Append("\\r"); break;
                case '\t': builder.Append("\\t"); break;
                default:
                    if (c < ' ')
                    {
                        builder.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                    }
                    else
                    {
                        builder.Append(c);
                    }

                    break;
            }
        }

        return builder.ToString();
    }
}

public static class AnalyticsEvents
{
    public const string RunStartName = "run_start";
    public const string GateResultName = "gate_result";
    public const string RunEndName = "run_end";
    public const string MemoryCallbackShownName = "memory_callback_shown";
    public const string FreeTextCapHitName = "free_text_cap_hit";
    public const string FallbackUsedName = "fallback_used";

    public static AnalyticsEvent RunStart(string mode, int rep)
    {
        return new AnalyticsEvent(RunStartName, new[] { P("mode", mode), P("rep", rep) });
    }

    public static AnalyticsEvent GateResult(
        string guardId,
        string outcome,
        string reason,
        int attempts,
        string claims,
        string tactics,
        bool textUsed,
        string judgeType,
        int latencyMs)
    {
        return new AnalyticsEvent(GateResultName, new[]
        {
            P("guard", guardId), P("outcome", outcome), P("reason", reason), P("attempts", attempts),
            P("claims", claims), P("tactics", tactics), P("text_used", textUsed),
            P("judge_type", judgeType), P("latency_ms", latencyMs)
        });
    }

    public static AnalyticsEvent RunEnd(string reason, int passed, int caught, bool vault, int gates)
    {
        return new AnalyticsEvent(RunEndName, new[]
        {
            P("reason", reason), P("passed", passed), P("caught", caught),
            P("vault", vault), P("gates", gates)
        });
    }

    public static AnalyticsEvent MemoryCallbackShown(string guardId)
    {
        return new AnalyticsEvent(MemoryCallbackShownName, new[] { P("guard", guardId) });
    }

    public static AnalyticsEvent FreeTextCapHit()
    {
        return new AnalyticsEvent(FreeTextCapHitName, null);
    }

    public static AnalyticsEvent FallbackUsed(string reason, int latencyMs)
    {
        return new AnalyticsEvent(FallbackUsedName, new[] { P("reason", reason), P("latency_ms", latencyMs) });
    }

    private static KeyValuePair<string, object> P(string key, object value)
    {
        return new KeyValuePair<string, object>(key, value);
    }
}