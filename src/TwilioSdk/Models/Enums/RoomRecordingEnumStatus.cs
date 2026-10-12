using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of the recording. Can be: <c>processing</c>, <c>completed</c>, or <c>deleted</c>. <c>processing</c> indicates the Recording is still being captured. <c>completed</c> indicates the Recording has been captured and is now available for download. <c>deleted</c> means the recording media has been deleted from the system, but its metadata is still available for historical purposes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoomRecordingEnumStatus>))]
public sealed record RoomRecordingEnumStatus : OpenStringEnum<RoomRecordingEnumStatus>
{
    private RoomRecordingEnumStatus(string value) : base(value)
    {
    }

    public static readonly RoomRecordingEnumStatus Processing = new("processing");

    public static readonly RoomRecordingEnumStatus Completed = new("completed");

    public static readonly RoomRecordingEnumStatus Deleted = new("deleted");

    public static readonly RoomRecordingEnumStatus Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onProcessing,
        Func<TResult> onCompleted,
        Func<TResult> onDeleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Processing => onProcessing(),
            _ when this == Completed => onCompleted(),
            _ when this == Deleted => onDeleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onProcessing,
        Action onCompleted,
        Action onDeleted,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Processing) onProcessing();
        else if (this == Completed) onCompleted();
        else if (this == Deleted) onDeleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
