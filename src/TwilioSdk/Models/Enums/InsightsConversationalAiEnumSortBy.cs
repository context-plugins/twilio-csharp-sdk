using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InsightsConversationalAiEnumSortBy>))]
public sealed record InsightsConversationalAiEnumSortBy : OpenStringEnum<InsightsConversationalAiEnumSortBy>
{
    private InsightsConversationalAiEnumSortBy(string value) : base(value)
    {
    }

    public static readonly InsightsConversationalAiEnumSortBy RecordCount = new("record_count");

    public static readonly InsightsConversationalAiEnumSortBy ScoredCount = new("scored_count");

    public static readonly InsightsConversationalAiEnumSortBy Total = new("total");

    public static readonly InsightsConversationalAiEnumSortBy Mean = new("mean");

    public static readonly InsightsConversationalAiEnumSortBy ScoredMean = new("scored_mean");

    public static readonly InsightsConversationalAiEnumSortBy Score = new("score");

    public TResult Match<TResult>(Func<TResult> onRecordCount,
        Func<TResult> onScoredCount,
        Func<TResult> onTotal,
        Func<TResult> onMean,
        Func<TResult> onScoredMean,
        Func<TResult> onScore,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RecordCount => onRecordCount(),
            _ when this == ScoredCount => onScoredCount(),
            _ when this == Total => onTotal(),
            _ when this == Mean => onMean(),
            _ when this == ScoredMean => onScoredMean(),
            _ when this == Score => onScore(),
            _ => otherwise(Value)
        };

    public void Match(Action onRecordCount,
        Action onScoredCount,
        Action onTotal,
        Action onMean,
        Action onScoredMean,
        Action onScore,
        Action<string> otherwise)
    {
        if (this == RecordCount) onRecordCount();
        else if (this == ScoredCount) onScoredCount();
        else if (this == Total) onTotal();
        else if (this == Mean) onMean();
        else if (this == ScoredMean) onScoredMean();
        else if (this == Score) onScore();
        else otherwise(Value);
    }
}
