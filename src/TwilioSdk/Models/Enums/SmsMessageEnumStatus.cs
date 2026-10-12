using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SmsMessageEnumStatus>))]
public sealed record SmsMessageEnumStatus : OpenStringEnum<SmsMessageEnumStatus>
{
    private SmsMessageEnumStatus(string value) : base(value)
    {
    }

    public static readonly SmsMessageEnumStatus Queued = new("queued");

    public static readonly SmsMessageEnumStatus Sending = new("sending");

    public static readonly SmsMessageEnumStatus Sent = new("sent");

    public static readonly SmsMessageEnumStatus Failed = new("failed");

    public static readonly SmsMessageEnumStatus Delivered = new("delivered");

    public static readonly SmsMessageEnumStatus Undelivered = new("undelivered");

    public static readonly SmsMessageEnumStatus Receiving = new("receiving");

    public static readonly SmsMessageEnumStatus Received = new("received");

    public static readonly SmsMessageEnumStatus Accepted = new("accepted");

    public static readonly SmsMessageEnumStatus Scheduled = new("scheduled");

    public static readonly SmsMessageEnumStatus Read = new("read");

    public static readonly SmsMessageEnumStatus PartiallyDelivered = new("partially_delivered");

    public static readonly SmsMessageEnumStatus Canceled = new("canceled");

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
