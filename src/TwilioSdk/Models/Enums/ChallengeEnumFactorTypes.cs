using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The Factor Type of this Challenge. Currently <c>push</c> and <c>totp</c> are supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChallengeEnumFactorTypes>))]
public sealed record ChallengeEnumFactorTypes : OpenStringEnum<ChallengeEnumFactorTypes>
{
    private ChallengeEnumFactorTypes(string value) : base(value)
    {
    }

    public static readonly ChallengeEnumFactorTypes Push = new("push");

    public static readonly ChallengeEnumFactorTypes Totp = new("totp");

    public static readonly ChallengeEnumFactorTypes Passkeys = new("passkeys");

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
