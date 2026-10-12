using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CallEnumEvent>))]
public sealed record CallEnumEvent : OpenStringEnum<CallEnumEvent>
{
    private CallEnumEvent(string value) : base(value)
    {
    }

    public static readonly CallEnumEvent Initiated = new("initiated");

    public static readonly CallEnumEvent Ringing = new("ringing");

    public static readonly CallEnumEvent Answered = new("answered");

    public static readonly CallEnumEvent Completed = new("completed");

    public TResult Match<TResult>(Func<TResult> onInitiated,
        Func<TResult> onRinging,
        Func<TResult> onAnswered,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initiated => onInitiated(),
            _ when this == Ringing => onRinging(),
            _ when this == Answered => onAnswered(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitiated,
        Action onRinging,
        Action onAnswered,
        Action onCompleted,
        Action<string> otherwise)
    {
        if (this == Initiated) onInitiated();
        else if (this == Ringing) onRinging();
        else if (this == Answered) onAnswered();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
