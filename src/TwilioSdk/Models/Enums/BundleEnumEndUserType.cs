using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<BundleEnumEndUserType>))]
public sealed record BundleEnumEndUserType : OpenStringEnum<BundleEnumEndUserType>
{
    private BundleEnumEndUserType(string value) : base(value)
    {
    }

    public static readonly BundleEnumEndUserType Individual = new("individual");

    public static readonly BundleEnumEndUserType Business = new("business");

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
