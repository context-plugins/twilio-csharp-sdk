using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The current status of the Task's assignment. Can be: <c>pending</c>, <c>reserved</c>, <c>assigned</c>, <c>canceled</c>, <c>wrapping</c>, or <c>completed</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TaskEnumStatus>))]
public sealed record TaskEnumStatus : OpenStringEnum<TaskEnumStatus>
{
    private TaskEnumStatus(string value) : base(value)
    {
    }

    public static readonly TaskEnumStatus Pending = new("pending");

    public static readonly TaskEnumStatus Reserved = new("reserved");

    public static readonly TaskEnumStatus Assigned = new("assigned");

    public static readonly TaskEnumStatus Canceled = new("canceled");

    public static readonly TaskEnumStatus Completed = new("completed");

    public static readonly TaskEnumStatus Wrapping = new("wrapping");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onReserved,
        Func<TResult> onAssigned,
        Func<TResult> onCanceled,
        Func<TResult> onCompleted,
        Func<TResult> onWrapping,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Reserved => onReserved(),
            _ when this == Assigned => onAssigned(),
            _ when this == Canceled => onCanceled(),
            _ when this == Completed => onCompleted(),
            _ when this == Wrapping => onWrapping(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onReserved,
        Action onAssigned,
        Action onCanceled,
        Action onCompleted,
        Action onWrapping,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Reserved) onReserved();
        else if (this == Assigned) onAssigned();
        else if (this == Canceled) onCanceled();
        else if (this == Completed) onCompleted();
        else if (this == Wrapping) onWrapping();
        else otherwise(Value);
    }
}
