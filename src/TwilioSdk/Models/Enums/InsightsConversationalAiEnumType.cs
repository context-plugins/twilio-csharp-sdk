using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InsightsConversationalAiEnumType>))]
public sealed record InsightsConversationalAiEnumType : OpenStringEnum<InsightsConversationalAiEnumType>
{
    private InsightsConversationalAiEnumType(string value) : base(value)
    {
    }

    public static readonly InsightsConversationalAiEnumType Metrics = new("metrics");

    public static readonly InsightsConversationalAiEnumType Summary = new("summary");

    public static readonly InsightsConversationalAiEnumType Trend = new("trend");

    public TResult Match<TResult>(Func<TResult> onMetrics,
        Func<TResult> onSummary,
        Func<TResult> onTrend,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Metrics => onMetrics(),
            _ when this == Summary => onSummary(),
            _ when this == Trend => onTrend(),
            _ => otherwise(Value)
        };

    public void Match(Action onMetrics, Action onSummary, Action onTrend, Action<string> otherwise)
    {
        if (this == Metrics) onMetrics();
        else if (this == Summary) onSummary();
        else if (this == Trend) onTrend();
        else otherwise(Value);
    }
}
