using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of the Message. Possible values: <c>accepted</c>, <c>scheduled</c>, <c>canceled</c>, <c>queued</c>, <c>sending</c>, <c>sent</c>, <c>failed</c>, <c>delivered</c>, <c>undelivered</c>, <c>receiving</c>, <c>received</c>, or <c>read</c> (WhatsApp only). For more information, See <see href="https://www.twilio.com/docs/sms/api/message-resource#message-status-values">detailed descriptions</see>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MessageEnumStatus>))]
public sealed record MessageEnumStatus : OpenStringEnum<MessageEnumStatus>
{
    private MessageEnumStatus(string value) : base(value)
    {
    }

    public static readonly MessageEnumStatus Queued = new("queued");

    public static readonly MessageEnumStatus Sending = new("sending");

    public static readonly MessageEnumStatus Sent = new("sent");

    public static readonly MessageEnumStatus Failed = new("failed");

    public static readonly MessageEnumStatus Delivered = new("delivered");

    public static readonly MessageEnumStatus Undelivered = new("undelivered");

    public static readonly MessageEnumStatus Receiving = new("receiving");

    public static readonly MessageEnumStatus Received = new("received");

    public static readonly MessageEnumStatus Accepted = new("accepted");

    public static readonly MessageEnumStatus Scheduled = new("scheduled");

    public static readonly MessageEnumStatus Read = new("read");

    public static readonly MessageEnumStatus PartiallyDelivered = new("partially_delivered");

    public static readonly MessageEnumStatus Canceled = new("canceled");

    public TResult Match<TResult>(Func<TResult> onQueued,
        Func<TResult> onSending,
        Func<TResult> onSent,
        Func<TResult> onFailed,
        Func<TResult> onDelivered,
        Func<TResult> onUndelivered,
        Func<TResult> onReceiving,
        Func<TResult> onReceived,
        Func<TResult> onAccepted,
        Func<TResult> onScheduled,
        Func<TResult> onRead,
        Func<TResult> onPartiallyDelivered,
        Func<TResult> onCanceled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == Sending => onSending(),
            _ when this == Sent => onSent(),
            _ when this == Failed => onFailed(),
            _ when this == Delivered => onDelivered(),
            _ when this == Undelivered => onUndelivered(),
            _ when this == Receiving => onReceiving(),
            _ when this == Received => onReceived(),
            _ when this == Accepted => onAccepted(),
            _ when this == Scheduled => onScheduled(),
            _ when this == Read => onRead(),
            _ when this == PartiallyDelivered => onPartiallyDelivered(),
            _ when this == Canceled => onCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued,
        Action onSending,
        Action onSent,
        Action onFailed,
        Action onDelivered,
        Action onUndelivered,
        Action onReceiving,
        Action onReceived,
        Action onAccepted,
        Action onScheduled,
        Action onRead,
        Action onPartiallyDelivered,
        Action onCanceled,
        Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == Sending) onSending();
        else if (this == Sent) onSent();
        else if (this == Failed) onFailed();
        else if (this == Delivered) onDelivered();
        else if (this == Undelivered) onUndelivered();
        else if (this == Receiving) onReceiving();
        else if (this == Received) onReceived();
        else if (this == Accepted) onAccepted();
        else if (this == Scheduled) onScheduled();
        else if (this == Read) onRead();
        else if (this == PartiallyDelivered) onPartiallyDelivered();
        else if (this == Canceled) onCanceled();
        else otherwise(Value);
    }
}
