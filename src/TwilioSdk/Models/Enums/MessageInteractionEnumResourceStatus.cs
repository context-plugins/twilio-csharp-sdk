using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Always empty for created Message Interactions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MessageInteractionEnumResourceStatus>))]
public sealed record MessageInteractionEnumResourceStatus : OpenStringEnum<MessageInteractionEnumResourceStatus>
{
    private MessageInteractionEnumResourceStatus(string value) : base(value)
    {
    }

    public static readonly MessageInteractionEnumResourceStatus Accepted = new("accepted");

    public static readonly MessageInteractionEnumResourceStatus Answered = new("answered");

    public static readonly MessageInteractionEnumResourceStatus Busy = new("busy");

    public static readonly MessageInteractionEnumResourceStatus Canceled = new("canceled");

    public static readonly MessageInteractionEnumResourceStatus Completed = new("completed");

    public static readonly MessageInteractionEnumResourceStatus Deleted = new("deleted");

    public static readonly MessageInteractionEnumResourceStatus Delivered = new("delivered");

    public static readonly MessageInteractionEnumResourceStatus DeliveryUnknown = new("delivery-unknown");

    public static readonly MessageInteractionEnumResourceStatus Failed = new("failed");

    public static readonly MessageInteractionEnumResourceStatus InProgress = new("in-progress");

    public static readonly MessageInteractionEnumResourceStatus Initiated = new("initiated");

    public static readonly MessageInteractionEnumResourceStatus NoAnswer = new("no-answer");

    public static readonly MessageInteractionEnumResourceStatus Queued = new("queued");

    public static readonly MessageInteractionEnumResourceStatus Received = new("received");

    public static readonly MessageInteractionEnumResourceStatus Receiving = new("receiving");

    public static readonly MessageInteractionEnumResourceStatus Ringing = new("ringing");

    public static readonly MessageInteractionEnumResourceStatus Scheduled = new("scheduled");

    public static readonly MessageInteractionEnumResourceStatus Sending = new("sending");

    public static readonly MessageInteractionEnumResourceStatus Sent = new("sent");

    public static readonly MessageInteractionEnumResourceStatus Undelivered = new("undelivered");

    public static readonly MessageInteractionEnumResourceStatus Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onAccepted,
        Func<TResult> onAnswered,
        Func<TResult> onBusy,
        Func<TResult> onCanceled,
        Func<TResult> onCompleted,
        Func<TResult> onDeleted,
        Func<TResult> onDelivered,
        Func<TResult> onDeliveryUnknown,
        Func<TResult> onFailed,
        Func<TResult> onInProgress,
        Func<TResult> onInitiated,
        Func<TResult> onNoAnswer,
        Func<TResult> onQueued,
        Func<TResult> onReceived,
        Func<TResult> onReceiving,
        Func<TResult> onRinging,
        Func<TResult> onScheduled,
        Func<TResult> onSending,
        Func<TResult> onSent,
        Func<TResult> onUndelivered,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Accepted => onAccepted(),
            _ when this == Answered => onAnswered(),
            _ when this == Busy => onBusy(),
            _ when this == Canceled => onCanceled(),
            _ when this == Completed => onCompleted(),
            _ when this == Deleted => onDeleted(),
            _ when this == Delivered => onDelivered(),
            _ when this == DeliveryUnknown => onDeliveryUnknown(),
            _ when this == Failed => onFailed(),
            _ when this == InProgress => onInProgress(),
            _ when this == Initiated => onInitiated(),
            _ when this == NoAnswer => onNoAnswer(),
            _ when this == Queued => onQueued(),
            _ when this == Received => onReceived(),
            _ when this == Receiving => onReceiving(),
            _ when this == Ringing => onRinging(),
            _ when this == Scheduled => onScheduled(),
            _ when this == Sending => onSending(),
            _ when this == Sent => onSent(),
            _ when this == Undelivered => onUndelivered(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccepted,
        Action onAnswered,
        Action onBusy,
        Action onCanceled,
        Action onCompleted,
        Action onDeleted,
        Action onDelivered,
        Action onDeliveryUnknown,
        Action onFailed,
        Action onInProgress,
        Action onInitiated,
        Action onNoAnswer,
        Action onQueued,
        Action onReceived,
        Action onReceiving,
        Action onRinging,
        Action onScheduled,
        Action onSending,
        Action onSent,
        Action onUndelivered,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == Accepted) onAccepted();
        else if (this == Answered) onAnswered();
        else if (this == Busy) onBusy();
        else if (this == Canceled) onCanceled();
        else if (this == Completed) onCompleted();
        else if (this == Deleted) onDeleted();
        else if (this == Delivered) onDelivered();
        else if (this == DeliveryUnknown) onDeliveryUnknown();
        else if (this == Failed) onFailed();
        else if (this == InProgress) onInProgress();
        else if (this == Initiated) onInitiated();
        else if (this == NoAnswer) onNoAnswer();
        else if (this == Queued) onQueued();
        else if (this == Received) onReceived();
        else if (this == Receiving) onReceiving();
        else if (this == Ringing) onRinging();
        else if (this == Scheduled) onScheduled();
        else if (this == Sending) onSending();
        else if (this == Sent) onSent();
        else if (this == Undelivered) onUndelivered();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
