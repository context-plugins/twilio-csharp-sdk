using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Brand Registration status. One of "PENDING", "APPROVED", "FAILED", "IN_REVIEW", "DELETION_PENDING", "DELETION_FAILED", "SUSPENDED".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BrandRegistrationsEnumStatus>))]
public sealed record BrandRegistrationsEnumStatus : OpenStringEnum<BrandRegistrationsEnumStatus>
{
    private BrandRegistrationsEnumStatus(string value) : base(value)
    {
    }

    public static readonly BrandRegistrationsEnumStatus Pending = new("PENDING");

    public static readonly BrandRegistrationsEnumStatus Approved = new("APPROVED");

    public static readonly BrandRegistrationsEnumStatus Failed = new("FAILED");

    public static readonly BrandRegistrationsEnumStatus InReview = new("IN_REVIEW");

    public static readonly BrandRegistrationsEnumStatus DeletionPending = new("DELETION_PENDING");

    public static readonly BrandRegistrationsEnumStatus DeletionFailed = new("DELETION_FAILED");

    public static readonly BrandRegistrationsEnumStatus Suspended = new("SUSPENDED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onApproved,
        Func<TResult> onFailed,
        Func<TResult> onInReview,
        Func<TResult> onDeletionPending,
        Func<TResult> onDeletionFailed,
        Func<TResult> onSuspended,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Approved => onApproved(),
            _ when this == Failed => onFailed(),
            _ when this == InReview => onInReview(),
            _ when this == DeletionPending => onDeletionPending(),
            _ when this == DeletionFailed => onDeletionFailed(),
            _ when this == Suspended => onSuspended(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onApproved,
        Action onFailed,
        Action onInReview,
        Action onDeletionPending,
        Action onDeletionFailed,
        Action onSuspended,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Approved) onApproved();
        else if (this == Failed) onFailed();
        else if (this == InReview) onInReview();
        else if (this == DeletionPending) onDeletionPending();
        else if (this == DeletionFailed) onDeletionFailed();
        else if (this == Suspended) onSuspended();
        else otherwise(Value);
    }
}
