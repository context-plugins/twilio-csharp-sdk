using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of the Session. Can be: <c>open</c>, <c>in-progress</c>, <c>closed</c>, <c>failed</c>, or <c>unknown</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SessionEnumStatus>))]
public sealed record SessionEnumStatus : OpenStringEnum<SessionEnumStatus>
{
    private SessionEnumStatus(string value) : base(value)
    {
    }

    public static readonly SessionEnumStatus Open = new("open");

    public static readonly SessionEnumStatus InProgress = new("in-progress");

    public static readonly SessionEnumStatus Closed = new("closed");

    public static readonly SessionEnumStatus Failed = new("failed");

    public static readonly SessionEnumStatus Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onOpen,
        Func<TResult> onInProgress,
        Func<TResult> onClosed,
        Func<TResult> onFailed,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Open => onOpen(),
            _ when this == InProgress => onInProgress(),
            _ when this == Closed => onClosed(),
            _ when this == Failed => onFailed(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpen,
        Action onInProgress,
        Action onClosed,
        Action onFailed,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == Open) onOpen();
        else if (this == InProgress) onInProgress();
        else if (this == Closed) onClosed();
        else if (this == Failed) onFailed();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
