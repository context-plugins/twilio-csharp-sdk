using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InsightsConversationalAiEnumGranularity>))]
public sealed record InsightsConversationalAiEnumGranularity : OpenStringEnum<InsightsConversationalAiEnumGranularity>
{
    private InsightsConversationalAiEnumGranularity(string value) : base(value)
    {
    }

    public static readonly InsightsConversationalAiEnumGranularity Days = new("days");

    public static readonly InsightsConversationalAiEnumGranularity Weeks = new("weeks");

    public static readonly InsightsConversationalAiEnumGranularity Months = new("months");

    public static readonly InsightsConversationalAiEnumGranularity Quarters = new("quarters");

    public static readonly InsightsConversationalAiEnumGranularity Years = new("years");

    public TResult Match<TResult>(Func<TResult> onDays,
        Func<TResult> onWeeks,
        Func<TResult> onMonths,
        Func<TResult> onQuarters,
        Func<TResult> onYears,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Days => onDays(),
            _ when this == Weeks => onWeeks(),
            _ when this == Months => onMonths(),
            _ when this == Quarters => onQuarters(),
            _ when this == Years => onYears(),
            _ => otherwise(Value)
        };

    public void Match(Action onDays,
        Action onWeeks,
        Action onMonths,
        Action onQuarters,
        Action onYears,
        Action<string> otherwise)
    {
        if (this == Days) onDays();
        else if (this == Weeks) onWeeks();
        else if (this == Months) onMonths();
        else if (this == Quarters) onQuarters();
        else if (this == Years) onYears();
        else otherwise(Value);
    }
}
