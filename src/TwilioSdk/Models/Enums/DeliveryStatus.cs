using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Delivery status of the Communication to this recipient.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeliveryStatus>))]
public sealed record DeliveryStatus : OpenStringEnum<DeliveryStatus>
{
    private DeliveryStatus(string value) : base(value)
    {
    }

    public static readonly DeliveryStatus Initiated = new("INITIATED");

    public static readonly DeliveryStatus InProgress = new("IN_PROGRESS");

    public static readonly DeliveryStatus Delivered = new("DELIVERED");

    public static readonly DeliveryStatus Completed = new("COMPLETED");

    public static readonly DeliveryStatus Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onInitiated,
        Func<TResult> onInProgress,
        Func<TResult> onDelivered,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initiated => onInitiated(),
            _ when this == InProgress => onInProgress(),
            _ when this == Delivered => onDelivered(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitiated,
        Action onInProgress,
        Action onDelivered,
        Action onCompleted,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Initiated) onInitiated();
        else if (this == InProgress) onInProgress();
        else if (this == Delivered) onDelivered();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
