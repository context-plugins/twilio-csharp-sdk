using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FactorEnumTotpAlgorithms>))]
public sealed record FactorEnumTotpAlgorithms : OpenStringEnum<FactorEnumTotpAlgorithms>
{
    private FactorEnumTotpAlgorithms(string value) : base(value)
    {
    }

    public static readonly FactorEnumTotpAlgorithms Sha1 = new("sha1");

    public static readonly FactorEnumTotpAlgorithms Sha256 = new("sha256");

    public static readonly FactorEnumTotpAlgorithms Sha512 = new("sha512");

    public TResult Match<TResult>(Func<TResult> onSha1,
        Func<TResult> onSha256,
        Func<TResult> onSha512,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sha1 => onSha1(),
            _ when this == Sha256 => onSha256(),
            _ when this == Sha512 => onSha512(),
            _ => otherwise(Value)
        };

    public void Match(Action onSha1, Action onSha256, Action onSha512, Action<string> otherwise)
    {
        if (this == Sha1) onSha1();
        else if (this == Sha256) onSha256();
        else if (this == Sha512) onSha512();
        else otherwise(Value);
    }
}
