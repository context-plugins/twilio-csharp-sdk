using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EligibilityEnumEligibilityStatus>))]
public sealed record EligibilityEnumEligibilityStatus : OpenStringEnum<EligibilityEnumEligibilityStatus>
{
    private EligibilityEnumEligibilityStatus(string value) : base(value)
    {
    }

    public static readonly EligibilityEnumEligibilityStatus Ineligible = new("ineligible");

    public static readonly EligibilityEnumEligibilityStatus Eligible = new("eligible");

    public TResult Match<TResult>(Func<TResult> onIneligible,
        Func<TResult> onEligible,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ineligible => onIneligible(),
            _ when this == Eligible => onEligible(),
            _ => otherwise(Value)
        };

    public void Match(Action onIneligible, Action onEligible, Action<string> otherwise)
    {
        if (this == Ineligible) onIneligible();
        else if (this == Eligible) onEligible();
        else otherwise(Value);
    }
}
