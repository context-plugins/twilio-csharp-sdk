using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of the recording. Can be: <c>processing</c>, <c>completed</c> and <c>absent</c>. For more detailed statuses on in-progress recordings, check out how to <see href="https://www.twilio.com/docs/voice/api/recording#update-a-recording-resource">Update a Recording Resource</see>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CallRecordingEnumStatus>))]
public sealed record CallRecordingEnumStatus : OpenStringEnum<CallRecordingEnumStatus>
{
    private CallRecordingEnumStatus(string value) : base(value)
    {
    }

    public static readonly CallRecordingEnumStatus InProgress = new("in-progress");

    public static readonly CallRecordingEnumStatus Paused = new("paused");

    public static readonly CallRecordingEnumStatus Stopped = new("stopped");

    public static readonly CallRecordingEnumStatus Processing = new("processing");

    public static readonly CallRecordingEnumStatus Completed = new("completed");

    public static readonly CallRecordingEnumStatus Absent = new("absent");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onPaused,
        Func<TResult> onStopped,
        Func<TResult> onProcessing,
        Func<TResult> onCompleted,
        Func<TResult> onAbsent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Paused => onPaused(),
            _ when this == Stopped => onStopped(),
            _ when this == Processing => onProcessing(),
            _ when this == Completed => onCompleted(),
            _ when this == Absent => onAbsent(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onPaused,
        Action onStopped,
        Action onProcessing,
        Action onCompleted,
        Action onAbsent,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Paused) onPaused();
        else if (this == Stopped) onStopped();
        else if (this == Processing) onProcessing();
        else if (this == Completed) onCompleted();
        else if (this == Absent) onAbsent();
        else otherwise(Value);
    }
}
