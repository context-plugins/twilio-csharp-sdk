using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The current status of the reservation. Can be: <c>pending</c>, <c>accepted</c>, <c>rejected</c>, <c>timeout</c>, <c>canceled</c>, or <c>rescinded</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WorkerReservationEnumStatus>))]
public sealed record WorkerReservationEnumStatus : OpenStringEnum<WorkerReservationEnumStatus>
{
    private WorkerReservationEnumStatus(string value) : base(value)
    {
    }

    public static readonly WorkerReservationEnumStatus Pending = new("pending");

    public static readonly WorkerReservationEnumStatus Accepted = new("accepted");

    public static readonly WorkerReservationEnumStatus Rejected = new("rejected");

    public static readonly WorkerReservationEnumStatus Timeout = new("timeout");

    public static readonly WorkerReservationEnumStatus Canceled = new("canceled");

    public static readonly WorkerReservationEnumStatus Rescinded = new("rescinded");

    public static readonly WorkerReservationEnumStatus Wrapping = new("wrapping");

    public static readonly WorkerReservationEnumStatus Completed = new("completed");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onAccepted,
        Func<TResult> onRejected,
        Func<TResult> onTimeout,
        Func<TResult> onCanceled,
        Func<TResult> onRescinded,
        Func<TResult> onWrapping,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Accepted => onAccepted(),
            _ when this == Rejected => onRejected(),
            _ when this == Timeout => onTimeout(),
            _ when this == Canceled => onCanceled(),
            _ when this == Rescinded => onRescinded(),
            _ when this == Wrapping => onWrapping(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onAccepted,
        Action onRejected,
        Action onTimeout,
        Action onCanceled,
        Action onRescinded,
        Action onWrapping,
        Action onCompleted,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Accepted) onAccepted();
        else if (this == Rejected) onRejected();
        else if (this == Timeout) onTimeout();
        else if (this == Canceled) onCanceled();
        else if (this == Rescinded) onRescinded();
        else if (this == Wrapping) onWrapping();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
