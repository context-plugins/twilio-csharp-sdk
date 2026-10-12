using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The verification status of the Supporting Document resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SupportingDocumentEnumStatus1>))]
public sealed record SupportingDocumentEnumStatus1 : OpenStringEnum<SupportingDocumentEnumStatus1>
{
    private SupportingDocumentEnumStatus1(string value) : base(value)
    {
    }

    public static readonly SupportingDocumentEnumStatus1 Draft = new("DRAFT");

    public static readonly SupportingDocumentEnumStatus1 PendingReview = new("PENDING_REVIEW");

    public static readonly SupportingDocumentEnumStatus1 Rejected = new("REJECTED");

    public static readonly SupportingDocumentEnumStatus1 Approved = new("APPROVED");

    public static readonly SupportingDocumentEnumStatus1 Expired = new("EXPIRED");

    public static readonly SupportingDocumentEnumStatus1 ProvisionallyApproved = new("PROVISIONALLY_APPROVED");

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
