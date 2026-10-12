using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The type of end user of the Bundle resource - can be <c>individual</c> or <c>business</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EndUserEnumType>))]
public sealed record EndUserEnumType : OpenStringEnum<EndUserEnumType>
{
    private EndUserEnumType(string value) : base(value)
    {
    }

    public static readonly EndUserEnumType Individual = new("individual");

    public static readonly EndUserEnumType Business = new("business");

    public TResult Match<TResult>(Func<TResult> onIndividual,
        Func<TResult> onBusiness,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Individual => onIndividual(),
            _ when this == Business => onBusiness(),
            _ => otherwise(Value)
        };

    public void Match(Action onIndividual, Action onBusiness, Action<string> otherwise)
    {
        if (this == Individual) onIndividual();
        else if (this == Business) onBusiness();
        else otherwise(Value);
    }
}
