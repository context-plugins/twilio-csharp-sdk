using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The compliance status of the Tollfree Verification record.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TollfreeVerificationEnumStatus>))]
public sealed record TollfreeVerificationEnumStatus : OpenStringEnum<TollfreeVerificationEnumStatus>
{
    private TollfreeVerificationEnumStatus(string value) : base(value)
    {
    }

    public static readonly TollfreeVerificationEnumStatus PendingReview = new("PENDING_REVIEW");

    public static readonly TollfreeVerificationEnumStatus InReview = new("IN_REVIEW");

    public static readonly TollfreeVerificationEnumStatus TwilioApproved = new("TWILIO_APPROVED");

    public static readonly TollfreeVerificationEnumStatus TwilioRejected = new("TWILIO_REJECTED");

    public TResult Match<TResult>(Func<TResult> onPendingReview,
        Func<TResult> onInReview,
        Func<TResult> onTwilioApproved,
        Func<TResult> onTwilioRejected,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingReview => onPendingReview(),
            _ when this == InReview => onInReview(),
            _ when this == TwilioApproved => onTwilioApproved(),
            _ when this == TwilioRejected => onTwilioRejected(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingReview,
        Action onInReview,
        Action onTwilioApproved,
        Action onTwilioRejected,
        Action<string> otherwise)
    {
        if (this == PendingReview) onPendingReview();
        else if (this == InReview) onInReview();
        else if (this == TwilioApproved) onTwilioApproved();
        else if (this == TwilioRejected) onTwilioRejected();
        else otherwise(Value);
    }
}
