using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CallSummariesEnumCallState>))]
public sealed record CallSummariesEnumCallState : OpenStringEnum<CallSummariesEnumCallState>
{
    private CallSummariesEnumCallState(string value) : base(value)
    {
    }

    public static readonly CallSummariesEnumCallState Ringing = new("ringing");

    public static readonly CallSummariesEnumCallState Completed = new("completed");

    public static readonly CallSummariesEnumCallState Busy = new("busy");

    public static readonly CallSummariesEnumCallState Fail = new("fail");

    public static readonly CallSummariesEnumCallState Noanswer = new("noanswer");

    public static readonly CallSummariesEnumCallState Canceled = new("canceled");

    public static readonly CallSummariesEnumCallState Answered = new("answered");

    public static readonly CallSummariesEnumCallState Undialed = new("undialed");

    public TResult Match<TResult>(Func<TResult> onRinging,
        Func<TResult> onCompleted,
        Func<TResult> onBusy,
        Func<TResult> onFail,
        Func<TResult> onNoanswer,
        Func<TResult> onCanceled,
        Func<TResult> onAnswered,
        Func<TResult> onUndialed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ringing => onRinging(),
            _ when this == Completed => onCompleted(),
            _ when this == Busy => onBusy(),
            _ when this == Fail => onFail(),
            _ when this == Noanswer => onNoanswer(),
            _ when this == Canceled => onCanceled(),
            _ when this == Answered => onAnswered(),
            _ when this == Undialed => onUndialed(),
            _ => otherwise(Value)
        };

    public void Match(Action onRinging,
        Action onCompleted,
        Action onBusy,
        Action onFail,
        Action onNoanswer,
        Action onCanceled,
        Action onAnswered,
        Action onUndialed,
        Action<string> otherwise)
    {
        if (this == Ringing) onRinging();
        else if (this == Completed) onCompleted();
        else if (this == Busy) onBusy();
        else if (this == Fail) onFail();
        else if (this == Noanswer) onNoanswer();
        else if (this == Canceled) onCanceled();
        else if (this == Answered) onAnswered();
        else if (this == Undialed) onUndialed();
        else otherwise(Value);
    }
}
