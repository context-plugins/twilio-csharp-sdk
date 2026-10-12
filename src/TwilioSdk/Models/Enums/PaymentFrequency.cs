using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PaymentFrequency>))]
public sealed record PaymentFrequency : OpenStringEnum<PaymentFrequency>
{
    private PaymentFrequency(string value) : base(value)
    {
    }

    public static readonly PaymentFrequency Quarterly = new("QUARTERLY");

    public static readonly PaymentFrequency Yearly = new("YEARLY");

    public TResult Match<TResult>(Func<TResult> onQuarterly, Func<TResult> onYearly, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Quarterly => onQuarterly(),
            _ when this == Yearly => onYearly(),
            _ => otherwise(Value)
        };

    public void Match(Action onQuarterly, Action onYearly, Action<string> otherwise)
    {
        if (this == Quarterly) onQuarterly();
        else if (this == Yearly) onYearly();
        else otherwise(Value);
    }
}
