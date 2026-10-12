using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TransferEnumTransferType>))]
public sealed record TransferEnumTransferType : OpenStringEnum<TransferEnumTransferType>
{
    private TransferEnumTransferType(string value) : base(value)
    {
    }

    public static readonly TransferEnumTransferType Warm = new("warm");

    public static readonly TransferEnumTransferType Cold = new("cold");

    public static readonly TransferEnumTransferType External = new("external");

    public TResult Match<TResult>(Func<TResult> onWarm,
        Func<TResult> onCold,
        Func<TResult> onExternal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Warm => onWarm(),
            _ when this == Cold => onCold(),
            _ when this == External => onExternal(),
            _ => otherwise(Value)
        };

    public void Match(Action onWarm, Action onCold, Action onExternal, Action<string> otherwise)
    {
        if (this == Warm) onWarm();
        else if (this == Cold) onCold();
        else if (this == External) onExternal();
        else otherwise(Value);
    }
}
