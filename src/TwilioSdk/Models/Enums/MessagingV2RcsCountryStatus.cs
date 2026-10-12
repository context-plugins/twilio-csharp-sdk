using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The country-level status. Based on the aggregation of the carrier-level status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MessagingV2RcsCountryStatus>))]
public sealed record MessagingV2RcsCountryStatus : OpenStringEnum<MessagingV2RcsCountryStatus>
{
    private MessagingV2RcsCountryStatus(string value) : base(value)
    {
    }

    public static readonly MessagingV2RcsCountryStatus Online = new("ONLINE");

    public static readonly MessagingV2RcsCountryStatus Offline = new("OFFLINE");

    public static readonly MessagingV2RcsCountryStatus TwilioReview = new("TWILIO_REVIEW");

    public static readonly MessagingV2RcsCountryStatus PendingVerification = new("PENDING_VERIFICATION");

    public TResult Match<TResult>(Func<TResult> onOnline,
        Func<TResult> onOffline,
        Func<TResult> onTwilioReview,
        Func<TResult> onPendingVerification,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Online => onOnline(),
            _ when this == Offline => onOffline(),
            _ when this == TwilioReview => onTwilioReview(),
            _ when this == PendingVerification => onPendingVerification(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnline,
        Action onOffline,
        Action onTwilioReview,
        Action onPendingVerification,
        Action<string> otherwise)
    {
        if (this == Online) onOnline();
        else if (this == Offline) onOffline();
        else if (this == TwilioReview) onTwilioReview();
        else if (this == PendingVerification) onPendingVerification();
        else otherwise(Value);
    }
}
