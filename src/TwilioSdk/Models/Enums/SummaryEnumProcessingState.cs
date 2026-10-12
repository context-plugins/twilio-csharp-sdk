using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SummaryEnumProcessingState>))]
public sealed record SummaryEnumProcessingState : OpenStringEnum<SummaryEnumProcessingState>
{
    private SummaryEnumProcessingState(string value) : base(value)
    {
    }

    public static readonly SummaryEnumProcessingState Complete = new("complete");

    public static readonly SummaryEnumProcessingState Partial = new("partial");

    public TResult Match<TResult>(Func<TResult> onComplete, Func<TResult> onPartial, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Complete => onComplete(),
            _ when this == Partial => onPartial(),
            _ => otherwise(Value)
        };

    public void Match(Action onComplete, Action onPartial, Action<string> otherwise)
    {
        if (this == Complete) onComplete();
        else if (this == Partial) onPartial();
        else otherwise(Value);
    }
}
