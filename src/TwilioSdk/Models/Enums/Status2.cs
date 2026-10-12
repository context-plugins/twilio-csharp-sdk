using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Status of the Sender ID Registration Application
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status2>))]
public sealed record Status2 : OpenStringEnum<Status2>
{
    private Status2(string value) : base(value)
    {
    }

    public static readonly Status2 Draft = new("DRAFT");

    public static readonly Status2 PendingReview = new("PENDING_REVIEW");

    public static readonly Status2 InReview = new("IN_REVIEW");

    public static readonly Status2 TwilioApproved = new("TWILIO_APPROVED");

    public static readonly Status2 TwilioRejected = new("TWILIO_REJECTED");

    public TResult Match<TResult>(Func<TResult> onDraft,
        Func<TResult> onPendingReview,
        Func<TResult> onInReview,
        Func<TResult> onTwilioApproved,
        Func<TResult> onTwilioRejected,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == PendingReview => onPendingReview(),
            _ when this == InReview => onInReview(),
            _ when this == TwilioApproved => onTwilioApproved(),
            _ when this == TwilioRejected => onTwilioRejected(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft,
        Action onPendingReview,
        Action onInReview,
        Action onTwilioApproved,
        Action onTwilioRejected,
        Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == PendingReview) onPendingReview();
        else if (this == InReview) onInReview();
        else if (this == TwilioApproved) onTwilioApproved();
        else if (this == TwilioRejected) onTwilioRejected();
        else otherwise(Value);
    }
}
