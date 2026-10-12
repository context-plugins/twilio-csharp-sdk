using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The Status of this Factor. One of <c>unverified</c> or <c>verified</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FactorEnumFactorStatuses>))]
public sealed record FactorEnumFactorStatuses : OpenStringEnum<FactorEnumFactorStatuses>
{
    private FactorEnumFactorStatuses(string value) : base(value)
    {
    }

    public static readonly FactorEnumFactorStatuses Unverified = new("unverified");

    public static readonly FactorEnumFactorStatuses Verified = new("verified");

    public TResult Match<TResult>(Func<TResult> onUnverified,
        Func<TResult> onVerified,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unverified => onUnverified(),
            _ when this == Verified => onVerified(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnverified, Action onVerified, Action<string> otherwise)
    {
        if (this == Unverified) onUnverified();
        else if (this == Verified) onVerified();
        else otherwise(Value);
    }
}
