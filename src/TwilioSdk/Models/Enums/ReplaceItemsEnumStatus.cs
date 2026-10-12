using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The verification status of the Bundle resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReplaceItemsEnumStatus>))]
public sealed record ReplaceItemsEnumStatus : OpenStringEnum<ReplaceItemsEnumStatus>
{
    private ReplaceItemsEnumStatus(string value) : base(value)
    {
    }

    public static readonly ReplaceItemsEnumStatus Draft = new("draft");

    public static readonly ReplaceItemsEnumStatus PendingReview = new("pending-review");

    public static readonly ReplaceItemsEnumStatus InReview = new("in-review");

    public static readonly ReplaceItemsEnumStatus TwilioRejected = new("twilio-rejected");

    public static readonly ReplaceItemsEnumStatus TwilioApproved = new("twilio-approved");

    public static readonly ReplaceItemsEnumStatus ProvisionallyApproved = new("provisionally-approved");

    public TResult Match<TResult>(Func<TResult> onDraft,
        Func<TResult> onPendingReview,
        Func<TResult> onInReview,
        Func<TResult> onTwilioRejected,
        Func<TResult> onTwilioApproved,
        Func<TResult> onProvisionallyApproved,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == PendingReview => onPendingReview(),
            _ when this == InReview => onInReview(),
            _ when this == TwilioRejected => onTwilioRejected(),
            _ when this == TwilioApproved => onTwilioApproved(),
            _ when this == ProvisionallyApproved => onProvisionallyApproved(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft,
        Action onPendingReview,
        Action onInReview,
        Action onTwilioRejected,
        Action onTwilioApproved,
        Action onProvisionallyApproved,
        Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == PendingReview) onPendingReview();
        else if (this == InReview) onInReview();
        else if (this == TwilioRejected) onTwilioRejected();
        else if (this == TwilioApproved) onTwilioApproved();
        else if (this == ProvisionallyApproved) onProvisionallyApproved();
        else otherwise(Value);
    }
}
