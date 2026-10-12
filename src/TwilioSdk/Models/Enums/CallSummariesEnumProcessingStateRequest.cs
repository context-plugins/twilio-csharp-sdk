using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CallSummariesEnumProcessingStateRequest>))]
public sealed record CallSummariesEnumProcessingStateRequest : OpenStringEnum<CallSummariesEnumProcessingStateRequest>
{
    private CallSummariesEnumProcessingStateRequest(string value) : base(value)
    {
    }

    public static readonly CallSummariesEnumProcessingStateRequest Completed = new("completed");

    public static readonly CallSummariesEnumProcessingStateRequest Started = new("started");

    public static readonly CallSummariesEnumProcessingStateRequest Partial = new("partial");

    public static readonly CallSummariesEnumProcessingStateRequest All = new("all");

    public TResult Match<TResult>(Func<TResult> onCompleted,
        Func<TResult> onStarted,
        Func<TResult> onPartial,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Completed => onCompleted(),
            _ when this == Started => onStarted(),
            _ when this == Partial => onPartial(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompleted, Action onStarted, Action onPartial, Action onAll, Action<string> otherwise)
    {
        if (this == Completed) onCompleted();
        else if (this == Started) onStarted();
        else if (this == Partial) onPartial();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
