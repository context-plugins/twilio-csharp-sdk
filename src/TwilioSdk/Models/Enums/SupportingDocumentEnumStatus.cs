using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The verification status of the Supporting Document resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SupportingDocumentEnumStatus>))]
public sealed record SupportingDocumentEnumStatus : OpenStringEnum<SupportingDocumentEnumStatus>
{
    private SupportingDocumentEnumStatus(string value) : base(value)
    {
    }

    public static readonly SupportingDocumentEnumStatus Draft = new("draft");

    public static readonly SupportingDocumentEnumStatus PendingReview = new("pending-review");

    public static readonly SupportingDocumentEnumStatus Rejected = new("rejected");

    public static readonly SupportingDocumentEnumStatus Approved = new("approved");

    public static readonly SupportingDocumentEnumStatus Expired = new("expired");

    public static readonly SupportingDocumentEnumStatus ProvisionallyApproved = new("provisionally-approved");

    public TResult Match<TResult>(Func<TResult> onDraft,
        Func<TResult> onPendingReview,
        Func<TResult> onRejected,
        Func<TResult> onApproved,
        Func<TResult> onExpired,
        Func<TResult> onProvisionallyApproved,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == PendingReview => onPendingReview(),
            _ when this == Rejected => onRejected(),
            _ when this == Approved => onApproved(),
            _ when this == Expired => onExpired(),
            _ when this == ProvisionallyApproved => onProvisionallyApproved(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft,
        Action onPendingReview,
        Action onRejected,
        Action onApproved,
        Action onExpired,
        Action onProvisionallyApproved,
        Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == PendingReview) onPendingReview();
        else if (this == Rejected) onRejected();
        else if (this == Approved) onApproved();
        else if (this == Expired) onExpired();
        else if (this == ProvisionallyApproved) onProvisionallyApproved();
        else otherwise(Value);
    }
}
