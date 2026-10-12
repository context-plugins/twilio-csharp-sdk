using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status4>))]
public sealed record Status4 : OpenStringEnum<Status4>
{
    private Status4(string value) : base(value)
    {
    }

    public static readonly Status4 Unknown = new("unknown");

    public static readonly Status4 CreationInProgress = new("creation-in-progress");

    public static readonly Status4 Ready = new("ready");

    public static readonly Status4 CreationFailed = new("creation-failed");

    public static readonly Status4 DeletionInProgress = new("deletion-in-progress");

    public static readonly Status4 Deleted = new("deleted");

    public static readonly Status4 DeletionFailed = new("deletion-failed");

    public TResult Match<TResult>(Func<TResult> onUnknown,
        Func<TResult> onCreationInProgress,
        Func<TResult> onReady,
        Func<TResult> onCreationFailed,
        Func<TResult> onDeletionInProgress,
        Func<TResult> onDeleted,
        Func<TResult> onDeletionFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unknown => onUnknown(),
            _ when this == CreationInProgress => onCreationInProgress(),
            _ when this == Ready => onReady(),
            _ when this == CreationFailed => onCreationFailed(),
            _ when this == DeletionInProgress => onDeletionInProgress(),
            _ when this == Deleted => onDeleted(),
            _ when this == DeletionFailed => onDeletionFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnknown,
        Action onCreationInProgress,
        Action onReady,
        Action onCreationFailed,
        Action onDeletionInProgress,
        Action onDeleted,
        Action onDeletionFailed,
        Action<string> otherwise)
    {
        if (this == Unknown) onUnknown();
        else if (this == CreationInProgress) onCreationInProgress();
        else if (this == Ready) onReady();
        else if (this == CreationFailed) onCreationFailed();
        else if (this == DeletionInProgress) onDeletionInProgress();
        else if (this == Deleted) onDeleted();
        else if (this == DeletionFailed) onDeletionFailed();
        else otherwise(Value);
    }
}
