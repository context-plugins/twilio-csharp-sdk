using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InsightsConversationalAiEnumTier>))]
public sealed record InsightsConversationalAiEnumTier : OpenStringEnum<InsightsConversationalAiEnumTier>
{
    private InsightsConversationalAiEnumTier(string value) : base(value)
    {
    }

    public static readonly InsightsConversationalAiEnumTier Low = new("Low");

    public static readonly InsightsConversationalAiEnumTier High = new("High");

    public static readonly InsightsConversationalAiEnumTier Neutral = new("Neutral");

    public TResult Match<TResult>(Func<TResult> onLow,
        Func<TResult> onHigh,
        Func<TResult> onNeutral,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Low => onLow(),
            _ when this == High => onHigh(),
            _ when this == Neutral => onNeutral(),
            _ => otherwise(Value)
        };

    public void Match(Action onLow, Action onHigh, Action onNeutral, Action<string> otherwise)
    {
        if (this == Low) onLow();
        else if (this == High) onHigh();
        else if (this == Neutral) onNeutral();
        else otherwise(Value);
    }
}
