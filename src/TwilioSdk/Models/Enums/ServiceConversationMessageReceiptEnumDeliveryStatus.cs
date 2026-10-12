using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The message delivery status, can be <c>read</c>, <c>failed</c>, <c>delivered</c>, <c>undelivered</c>, <c>sent</c> or null.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceConversationMessageReceiptEnumDeliveryStatus>))]
public sealed record ServiceConversationMessageReceiptEnumDeliveryStatus : OpenStringEnum<ServiceConversationMessageReceiptEnumDeliveryStatus>
{
    private ServiceConversationMessageReceiptEnumDeliveryStatus(string value) : base(value)
    {
    }

    public static readonly ServiceConversationMessageReceiptEnumDeliveryStatus Read = new("read");

    public static readonly ServiceConversationMessageReceiptEnumDeliveryStatus Failed = new("failed");

    public static readonly ServiceConversationMessageReceiptEnumDeliveryStatus Delivered = new("delivered");

    public static readonly ServiceConversationMessageReceiptEnumDeliveryStatus Undelivered = new("undelivered");

    public static readonly ServiceConversationMessageReceiptEnumDeliveryStatus Sent = new("sent");

    public TResult Match<TResult>(Func<TResult> onRead,
        Func<TResult> onFailed,
        Func<TResult> onDelivered,
        Func<TResult> onUndelivered,
        Func<TResult> onSent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Read => onRead(),
            _ when this == Failed => onFailed(),
            _ when this == Delivered => onDelivered(),
            _ when this == Undelivered => onUndelivered(),
            _ when this == Sent => onSent(),
            _ => otherwise(Value)
        };

    public void Match(Action onRead,
        Action onFailed,
        Action onDelivered,
        Action onUndelivered,
        Action onSent,
        Action<string> otherwise)
    {
        if (this == Read) onRead();
        else if (this == Failed) onFailed();
        else if (this == Delivered) onDelivered();
        else if (this == Undelivered) onUndelivered();
        else if (this == Sent) onSent();
        else otherwise(Value);
    }
}
