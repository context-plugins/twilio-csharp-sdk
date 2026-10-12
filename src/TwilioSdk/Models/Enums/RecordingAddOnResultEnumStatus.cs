using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of the result. Can be: <c>canceled</c>, <c>completed</c>, <c>deleted</c>, <c>failed</c>, <c>in-progress</c>, <c>init</c>, <c>processing</c>, <c>queued</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RecordingAddOnResultEnumStatus>))]
public sealed record RecordingAddOnResultEnumStatus : OpenStringEnum<RecordingAddOnResultEnumStatus>
{
    private RecordingAddOnResultEnumStatus(string value) : base(value)
    {
    }

    public static readonly RecordingAddOnResultEnumStatus Canceled = new("canceled");

    public static readonly RecordingAddOnResultEnumStatus Completed = new("completed");

    public static readonly RecordingAddOnResultEnumStatus Deleted = new("deleted");

    public static readonly RecordingAddOnResultEnumStatus Failed = new("failed");

    public static readonly RecordingAddOnResultEnumStatus InProgress = new("in-progress");

    public static readonly RecordingAddOnResultEnumStatus Init = new("init");

    public static readonly RecordingAddOnResultEnumStatus Processing = new("processing");

    public static readonly RecordingAddOnResultEnumStatus Queued = new("queued");

    public TResult Match<TResult>(Func<TResult> onCanceled,
        Func<TResult> onCompleted,
        Func<TResult> onDeleted,
        Func<TResult> onFailed,
        Func<TResult> onInProgress,
        Func<TResult> onInit,
        Func<TResult> onProcessing,
        Func<TResult> onQueued,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Canceled => onCanceled(),
            _ when this == Completed => onCompleted(),
            _ when this == Deleted => onDeleted(),
            _ when this == Failed => onFailed(),
            _ when this == InProgress => onInProgress(),
            _ when this == Init => onInit(),
            _ when this == Processing => onProcessing(),
            _ when this == Queued => onQueued(),
            _ => otherwise(Value)
        };

    public void Match(Action onCanceled,
        Action onCompleted,
        Action onDeleted,
        Action onFailed,
        Action onInProgress,
        Action onInit,
        Action onProcessing,
        Action onQueued,
        Action<string> otherwise)
    {
        if (this == Canceled) onCanceled();
        else if (this == Completed) onCompleted();
        else if (this == Deleted) onDeleted();
        else if (this == Failed) onFailed();
        else if (this == InProgress) onInProgress();
        else if (this == Init) onInit();
        else if (this == Processing) onProcessing();
        else if (this == Queued) onQueued();
        else otherwise(Value);
    }
}
