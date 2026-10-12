using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ReplaceItemsEnumEndUserType>))]
public sealed record ReplaceItemsEnumEndUserType : OpenStringEnum<ReplaceItemsEnumEndUserType>
{
    private ReplaceItemsEnumEndUserType(string value) : base(value)
    {
    }

    public static readonly ReplaceItemsEnumEndUserType Individual = new("individual");

    public static readonly ReplaceItemsEnumEndUserType Business = new("business");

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
