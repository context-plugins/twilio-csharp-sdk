using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The state of the application.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<State>))]
public sealed record State : OpenStringEnum<State>
{
    private State(string value) : base(value)
    {
    }

    public static readonly State Draft = new("DRAFT");

    public static readonly State TwilioReview = new("TWILIO_REVIEW");

    public static readonly State PendingPayment = new("PENDING_PAYMENT");

    public static readonly State PaymentFailed = new("PAYMENT_FAILED");

    public static readonly State InProvisioning = new("IN_PROVISIONING");

    public static readonly State PendingCarrier = new("PENDING_CARRIER");

    public static readonly State Approved = new("APPROVED");

    public static readonly State CorrectionsNeeded = new("CORRECTIONS_NEEDED");

    public static readonly State Canceled = new("CANCELED");

    public static readonly State Archived = new("ARCHIVED");

    public TResult Match<TResult>(Func<TResult> onDraft,
        Func<TResult> onTwilioReview,
        Func<TResult> onPendingPayment,
        Func<TResult> onPaymentFailed,
        Func<TResult> onInProvisioning,
        Func<TResult> onPendingCarrier,
        Func<TResult> onApproved,
        Func<TResult> onCorrectionsNeeded,
        Func<TResult> onCanceled,
        Func<TResult> onArchived,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == TwilioReview => onTwilioReview(),
            _ when this == PendingPayment => onPendingPayment(),
            _ when this == PaymentFailed => onPaymentFailed(),
            _ when this == InProvisioning => onInProvisioning(),
            _ when this == PendingCarrier => onPendingCarrier(),
            _ when this == Approved => onApproved(),
            _ when this == CorrectionsNeeded => onCorrectionsNeeded(),
            _ when this == Canceled => onCanceled(),
            _ when this == Archived => onArchived(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft,
        Action onTwilioReview,
        Action onPendingPayment,
        Action onPaymentFailed,
        Action onInProvisioning,
        Action onPendingCarrier,
        Action onApproved,
        Action onCorrectionsNeeded,
        Action onCanceled,
        Action onArchived,
        Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == TwilioReview) onTwilioReview();
        else if (this == PendingPayment) onPendingPayment();
        else if (this == PaymentFailed) onPaymentFailed();
        else if (this == InProvisioning) onInProvisioning();
        else if (this == PendingCarrier) onPendingCarrier();
        else if (this == Approved) onApproved();
        else if (this == CorrectionsNeeded) onCorrectionsNeeded();
        else if (this == Canceled) onCanceled();
        else if (this == Archived) onArchived();
        else otherwise(Value);
    }
}
