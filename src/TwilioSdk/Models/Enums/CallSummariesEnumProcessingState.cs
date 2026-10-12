using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CallSummariesEnumProcessingState>))]
public sealed record CallSummariesEnumProcessingState : OpenStringEnum<CallSummariesEnumProcessingState>
{
    private CallSummariesEnumProcessingState(string value) : base(value)
    {
    }

    public static readonly CallSummariesEnumProcessingState Complete = new("complete");

    public static readonly CallSummariesEnumProcessingState Partial = new("partial");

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
