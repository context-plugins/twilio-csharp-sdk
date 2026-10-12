using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<JobStatus>))]
public sealed record JobStatus : OpenStringEnum<JobStatus>
{
    private JobStatus(string value) : base(value)
    {
    }

    public static readonly JobStatus Created = new("CREATED");

    public static readonly JobStatus FileReceived = new("FILE_RECEIVED");

    public static readonly JobStatus Queued = new("QUEUED");

    public static readonly JobStatus InProgress = new("IN_PROGRESS");

    public static readonly JobStatus Completed = new("COMPLETED");

    public static readonly JobStatus Failed = new("FAILED");

    public static readonly JobStatus Stopped = new("STOPPED");

    public static readonly JobStatus StopRequested = new("STOP_REQUESTED");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onFileReceived,
        Func<TResult> onQueued,
        Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onStopped,
        Func<TResult> onStopRequested,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == FileReceived => onFileReceived(),
            _ when this == Queued => onQueued(),
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Stopped => onStopped(),
            _ when this == StopRequested => onStopRequested(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated,
        Action onFileReceived,
        Action onQueued,
        Action onInProgress,
        Action onCompleted,
        Action onFailed,
        Action onStopped,
        Action onStopRequested,
        Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == FileReceived) onFileReceived();
        else if (this == Queued) onQueued();
        else if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Stopped) onStopped();
        else if (this == StopRequested) onStopRequested();
        else otherwise(Value);
    }
}
