using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The verification status of the Customer-Profile resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CustomerProfileEnumStatus>))]
public sealed record CustomerProfileEnumStatus : OpenStringEnum<CustomerProfileEnumStatus>
{
    private CustomerProfileEnumStatus(string value) : base(value)
    {
    }

    public static readonly CustomerProfileEnumStatus Draft = new("draft");

    public static readonly CustomerProfileEnumStatus PendingReview = new("pending-review");

    public static readonly CustomerProfileEnumStatus InReview = new("in-review");

    public static readonly CustomerProfileEnumStatus TwilioRejected = new("twilio-rejected");

    public static readonly CustomerProfileEnumStatus TwilioApproved = new("twilio-approved");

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
