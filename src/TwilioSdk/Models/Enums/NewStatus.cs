using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The new status to set for the port in request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NewStatus>))]
public sealed record NewStatus : OpenStringEnum<NewStatus>
{
    private NewStatus(string value) : base(value)
    {
    }

    public static readonly NewStatus InReview = new("in_review");

    public static readonly NewStatus WaitingForSignature = new("waiting_for_signature");

    public static readonly NewStatus PortSubmitted = new("port_submitted");

    public static readonly NewStatus PortRejected = new("port_rejected");

    public static readonly NewStatus PortPending = new("port_pending");

    public static readonly NewStatus Canceled = new("canceled");

    public static readonly NewStatus Completed = new("completed");

    public static readonly NewStatus Canceling = new("canceling");

    public TResult Match<TResult>(Func<TResult> onInReview,
        Func<TResult> onWaitingForSignature,
        Func<TResult> onPortSubmitted,
        Func<TResult> onPortRejected,
        Func<TResult> onPortPending,
        Func<TResult> onCanceled,
        Func<TResult> onCompleted,
        Func<TResult> onCanceling,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InReview => onInReview(),
            _ when this == WaitingForSignature => onWaitingForSignature(),
            _ when this == PortSubmitted => onPortSubmitted(),
            _ when this == PortRejected => onPortRejected(),
            _ when this == PortPending => onPortPending(),
            _ when this == Canceled => onCanceled(),
            _ when this == Completed => onCompleted(),
            _ when this == Canceling => onCanceling(),
            _ => otherwise(Value)
        };

    public void Match(Action onInReview,
        Action onWaitingForSignature,
        Action onPortSubmitted,
        Action onPortRejected,
        Action onPortPending,
        Action onCanceled,
        Action onCompleted,
        Action onCanceling,
        Action<string> otherwise)
    {
        if (this == InReview) onInReview();
        else if (this == WaitingForSignature) onWaitingForSignature();
        else if (this == PortSubmitted) onPortSubmitted();
        else if (this == PortRejected) onPortRejected();
        else if (this == PortPending) onPortPending();
        else if (this == Canceled) onCanceled();
        else if (this == Completed) onCompleted();
        else if (this == Canceling) onCanceling();
        else otherwise(Value);
    }
}
