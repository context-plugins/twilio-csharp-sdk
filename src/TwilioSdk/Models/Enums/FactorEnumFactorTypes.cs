using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The Type of this Factor. Currently <c>push</c> and <c>totp</c> are supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FactorEnumFactorTypes>))]
public sealed record FactorEnumFactorTypes : OpenStringEnum<FactorEnumFactorTypes>
{
    private FactorEnumFactorTypes(string value) : base(value)
    {
    }

    public static readonly FactorEnumFactorTypes Push = new("push");

    public static readonly FactorEnumFactorTypes Totp = new("totp");

    public static readonly FactorEnumFactorTypes Passkeys = new("passkeys");

    public TResult Match<TResult>(Func<TResult> onPush,
        Func<TResult> onTotp,
        Func<TResult> onPasskeys,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Push => onPush(),
            _ when this == Totp => onTotp(),
            _ when this == Passkeys => onPasskeys(),
            _ => otherwise(Value)
        };

    public void Match(Action onPush, Action onTotp, Action onPasskeys, Action<string> otherwise)
    {
        if (this == Push) onPush();
        else if (this == Totp) onTotp();
        else if (this == Passkeys) onPasskeys();
        else otherwise(Value);
    }
}
