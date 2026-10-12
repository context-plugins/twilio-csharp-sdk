using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The type of the Transfer. Can be: <c>cold</c>, <c>warm</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InteractionTransferEnumTransferType>))]
public sealed record InteractionTransferEnumTransferType : OpenStringEnum<InteractionTransferEnumTransferType>
{
    private InteractionTransferEnumTransferType(string value) : base(value)
    {
    }

    public static readonly InteractionTransferEnumTransferType Warm = new("warm");

    public static readonly InteractionTransferEnumTransferType Cold = new("cold");

    public static readonly InteractionTransferEnumTransferType External = new("external");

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
