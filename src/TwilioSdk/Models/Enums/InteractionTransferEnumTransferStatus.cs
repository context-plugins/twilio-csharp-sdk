using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of the Transfer. Can be: <c>active</c>, <c>completed</c>, <c>failed</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InteractionTransferEnumTransferStatus>))]
public sealed record InteractionTransferEnumTransferStatus : OpenStringEnum<InteractionTransferEnumTransferStatus>
{
    private InteractionTransferEnumTransferStatus(string value) : base(value)
    {
    }

    public static readonly InteractionTransferEnumTransferStatus Active = new("active");

    public static readonly InteractionTransferEnumTransferStatus Failed = new("failed");

    public static readonly InteractionTransferEnumTransferStatus Completed = new("completed");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onFailed,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Failed => onFailed(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onFailed, Action onCompleted, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Failed) onFailed();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
