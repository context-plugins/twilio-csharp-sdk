using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of the recording. Can be: <c>processing</c>, <c>completed</c>, <c>absent</c> or <c>deleted</c>. For information about more detailed statuses on in-progress recordings, check out how to <see href="https://www.twilio.com/docs/voice/api/recording#update-a-recording-resource">Update a Recording Resource</see>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RecordingEnumStatus>))]
public sealed record RecordingEnumStatus : OpenStringEnum<RecordingEnumStatus>
{
    private RecordingEnumStatus(string value) : base(value)
    {
    }

    public static readonly RecordingEnumStatus InProgress = new("in-progress");

    public static readonly RecordingEnumStatus Paused = new("paused");

    public static readonly RecordingEnumStatus Stopped = new("stopped");

    public static readonly RecordingEnumStatus Processing = new("processing");

    public static readonly RecordingEnumStatus Completed = new("completed");

    public static readonly RecordingEnumStatus Absent = new("absent");

    public static readonly RecordingEnumStatus Deleted = new("deleted");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onPaused,
        Func<TResult> onStopped,
        Func<TResult> onProcessing,
        Func<TResult> onCompleted,
        Func<TResult> onAbsent,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Paused => onPaused(),
            _ when this == Stopped => onStopped(),
            _ when this == Processing => onProcessing(),
            _ when this == Completed => onCompleted(),
            _ when this == Absent => onAbsent(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onPaused,
        Action onStopped,
        Action onProcessing,
        Action onCompleted,
        Action onAbsent,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Paused) onPaused();
        else if (this == Stopped) onStopped();
        else if (this == Processing) onProcessing();
        else if (this == Completed) onCompleted();
        else if (this == Absent) onAbsent();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
