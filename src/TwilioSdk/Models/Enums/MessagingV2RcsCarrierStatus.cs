using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The carrier-level status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MessagingV2RcsCarrierStatus>))]
public sealed record MessagingV2RcsCarrierStatus : OpenStringEnum<MessagingV2RcsCarrierStatus>
{
    private MessagingV2RcsCarrierStatus(string value) : base(value)
    {
    }

    public static readonly MessagingV2RcsCarrierStatus Unknown = new("UNKNOWN");

    public static readonly MessagingV2RcsCarrierStatus Unlaunched = new("UNLAUNCHED");

    public static readonly MessagingV2RcsCarrierStatus CarrierReview = new("CARRIER_REVIEW");

    public static readonly MessagingV2RcsCarrierStatus Approved = new("APPROVED");

    public static readonly MessagingV2RcsCarrierStatus Rejected = new("REJECTED");

    public static readonly MessagingV2RcsCarrierStatus Suspended = new("SUSPENDED");

    public TResult Match<TResult>(Func<TResult> onUnknown,
        Func<TResult> onUnlaunched,
        Func<TResult> onCarrierReview,
        Func<TResult> onApproved,
        Func<TResult> onRejected,
        Func<TResult> onSuspended,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unknown => onUnknown(),
            _ when this == Unlaunched => onUnlaunched(),
            _ when this == CarrierReview => onCarrierReview(),
            _ when this == Approved => onApproved(),
            _ when this == Rejected => onRejected(),
            _ when this == Suspended => onSuspended(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnknown,
        Action onUnlaunched,
        Action onCarrierReview,
        Action onApproved,
        Action onRejected,
        Action onSuspended,
        Action<string> otherwise)
    {
        if (this == Unknown) onUnknown();
        else if (this == Unlaunched) onUnlaunched();
        else if (this == CarrierReview) onCarrierReview();
        else if (this == Approved) onApproved();
        else if (this == Rejected) onRejected();
        else if (this == Suspended) onSuspended();
        else otherwise(Value);
    }
}
