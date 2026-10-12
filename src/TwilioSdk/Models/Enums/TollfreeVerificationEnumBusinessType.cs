using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The type of business, valid values are PRIVATE_PROFIT, PUBLIC_PROFIT, NON_PROFIT, SOLE_PROPRIETOR, GOVERNMENT. Required field., Type of Business.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TollfreeVerificationEnumBusinessType>))]
public sealed record TollfreeVerificationEnumBusinessType : OpenStringEnum<TollfreeVerificationEnumBusinessType>
{
    private TollfreeVerificationEnumBusinessType(string value) : base(value)
    {
    }

    public static readonly TollfreeVerificationEnumBusinessType PrivateProfit = new("PRIVATE_PROFIT");

    public static readonly TollfreeVerificationEnumBusinessType PublicProfit = new("PUBLIC_PROFIT");

    public static readonly TollfreeVerificationEnumBusinessType SoleProprietor = new("SOLE_PROPRIETOR");

    public static readonly TollfreeVerificationEnumBusinessType NonProfit = new("NON_PROFIT");

    public static readonly TollfreeVerificationEnumBusinessType Government = new("GOVERNMENT");

    public TResult Match<TResult>(Func<TResult> onPrivateProfit,
        Func<TResult> onPublicProfit,
        Func<TResult> onSoleProprietor,
        Func<TResult> onNonProfit,
        Func<TResult> onGovernment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PrivateProfit => onPrivateProfit(),
            _ when this == PublicProfit => onPublicProfit(),
            _ when this == SoleProprietor => onSoleProprietor(),
            _ when this == NonProfit => onNonProfit(),
            _ when this == Government => onGovernment(),
            _ => otherwise(Value)
        };

    public void Match(Action onPrivateProfit,
        Action onPublicProfit,
        Action onSoleProprietor,
        Action onNonProfit,
        Action onGovernment,
        Action<string> otherwise)
    {
        if (this == PrivateProfit) onPrivateProfit();
        else if (this == PublicProfit) onPublicProfit();
        else if (this == SoleProprietor) onSoleProprietor();
        else if (this == NonProfit) onNonProfit();
        else if (this == Government) onGovernment();
        else otherwise(Value);
    }
}
