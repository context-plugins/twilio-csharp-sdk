using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of this call. Can be: <c>queued</c>, <c>ringing</c>, <c>in-progress</c>, <c>canceled</c>, <c>completed</c>, <c>failed</c>, <c>busy</c> or <c>no-answer</c>. See <see href="https://www.twilio.com/docs/voice/api/call-resource#call-status-values">Call Status Values</see> below for more information.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CallEnumStatus>))]
public sealed record CallEnumStatus : OpenStringEnum<CallEnumStatus>
{
    private CallEnumStatus(string value) : base(value)
    {
    }

    public static readonly CallEnumStatus Queued = new("queued");

    public static readonly CallEnumStatus Ringing = new("ringing");

    public static readonly CallEnumStatus InProgress = new("in-progress");

    public static readonly CallEnumStatus Completed = new("completed");

    public static readonly CallEnumStatus Busy = new("busy");

    public static readonly CallEnumStatus Failed = new("failed");

    public static readonly CallEnumStatus NoAnswer = new("no-answer");

    public static readonly CallEnumStatus Canceled = new("canceled");

    public TResult Match<TResult>(Func<TResult> onQueued,
        Func<TResult> onRinging,
        Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onBusy,
        Func<TResult> onFailed,
        Func<TResult> onNoAnswer,
        Func<TResult> onCanceled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == Ringing => onRinging(),
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Busy => onBusy(),
            _ when this == Failed => onFailed(),
            _ when this == NoAnswer => onNoAnswer(),
            _ when this == Canceled => onCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued,
        Action onRinging,
        Action onInProgress,
        Action onCompleted,
        Action onBusy,
        Action onFailed,
        Action onNoAnswer,
        Action onCanceled,
        Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == Ringing) onRinging();
        else if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Busy) onBusy();
        else if (this == Failed) onFailed();
        else if (this == NoAnswer) onNoAnswer();
        else if (this == Canceled) onCanceled();
        else otherwise(Value);
    }
}
