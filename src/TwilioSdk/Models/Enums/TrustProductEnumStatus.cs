using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The verification status of the Trust Product resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TrustProductEnumStatus>))]
public sealed record TrustProductEnumStatus : OpenStringEnum<TrustProductEnumStatus>
{
    private TrustProductEnumStatus(string value) : base(value)
    {
    }

    public static readonly TrustProductEnumStatus Draft = new("draft");

    public static readonly TrustProductEnumStatus PendingReview = new("pending-review");

    public static readonly TrustProductEnumStatus InReview = new("in-review");

    public static readonly TrustProductEnumStatus TwilioRejected = new("twilio-rejected");

    public static readonly TrustProductEnumStatus TwilioApproved = new("twilio-approved");

    public TResult Match<TResult>(Func<TResult> onDraft,
        Func<TResult> onPendingReview,
        Func<TResult> onInReview,
        Func<TResult> onTwilioRejected,
        Func<TResult> onTwilioApproved,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == PendingReview => onPendingReview(),
            _ when this == InReview => onInReview(),
            _ when this == TwilioRejected => onTwilioRejected(),
            _ when this == TwilioApproved => onTwilioApproved(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft,
        Action onPendingReview,
        Action onInReview,
        Action onTwilioRejected,
        Action onTwilioApproved,
        Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == PendingReview) onPendingReview();
        else if (this == InReview) onInReview();
        else if (this == TwilioRejected) onTwilioRejected();
        else if (this == TwilioApproved) onTwilioApproved();
        else otherwise(Value);
    }
}
