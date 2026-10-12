using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TransferEnumTransferStatus>))]
public sealed record TransferEnumTransferStatus : OpenStringEnum<TransferEnumTransferStatus>
{
    private TransferEnumTransferStatus(string value) : base(value)
    {
    }

    public static readonly TransferEnumTransferStatus Active = new("active");

    public static readonly TransferEnumTransferStatus Failed = new("failed");

    public static readonly TransferEnumTransferStatus Completed = new("completed");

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
