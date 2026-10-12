using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The current status of the reservation. Can be: <c>pending</c>, <c>accepted</c>, <c>rejected</c>, or <c>timeout</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TaskReservationEnumStatus>))]
public sealed record TaskReservationEnumStatus : OpenStringEnum<TaskReservationEnumStatus>
{
    private TaskReservationEnumStatus(string value) : base(value)
    {
    }

    public static readonly TaskReservationEnumStatus Pending = new("pending");

    public static readonly TaskReservationEnumStatus Accepted = new("accepted");

    public static readonly TaskReservationEnumStatus Rejected = new("rejected");

    public static readonly TaskReservationEnumStatus Timeout = new("timeout");

    public static readonly TaskReservationEnumStatus Canceled = new("canceled");

    public static readonly TaskReservationEnumStatus Rescinded = new("rescinded");

    public static readonly TaskReservationEnumStatus Wrapping = new("wrapping");

    public static readonly TaskReservationEnumStatus Completed = new("completed");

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
