using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The type of customer account in the losing carrier. This should either be: 'Individual' or 'Business'., The type of End User the regulation requires - can be <c>Individual</c> or <c>Business</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CustomerType>))]
public sealed record CustomerType : OpenStringEnum<CustomerType>
{
    private CustomerType(string value) : base(value)
    {
    }

    public static readonly CustomerType Business = new("Business");

    public static readonly CustomerType Individual = new("Individual");

    public TResult Match<TResult>(Func<TResult> onBusiness,
        Func<TResult> onIndividual,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Business => onBusiness(),
            _ when this == Individual => onIndividual(),
            _ => otherwise(Value)
        };

    public void Match(Action onBusiness, Action onIndividual, Action<string> otherwise)
    {
        if (this == Business) onBusiness();
        else if (this == Individual) onIndividual();
        else otherwise(Value);
    }
}
