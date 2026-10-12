using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Type of bank account if payment source is ACH. One of <c>consumer-checking</c>, <c>consumer-savings</c>, or <c>commercial-checking</c>. The default value is <c>consumer-checking</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PaymentsEnumBankAccountType>))]
public sealed record PaymentsEnumBankAccountType : OpenStringEnum<PaymentsEnumBankAccountType>
{
    private PaymentsEnumBankAccountType(string value) : base(value)
    {
    }

    public static readonly PaymentsEnumBankAccountType ConsumerChecking = new("consumer-checking");

    public static readonly PaymentsEnumBankAccountType ConsumerSavings = new("consumer-savings");

    public static readonly PaymentsEnumBankAccountType CommercialChecking = new("commercial-checking");

    public TResult Match<TResult>(Func<TResult> onConsumerChecking,
        Func<TResult> onConsumerSavings,
        Func<TResult> onCommercialChecking,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ConsumerChecking => onConsumerChecking(),
            _ when this == ConsumerSavings => onConsumerSavings(),
            _ when this == CommercialChecking => onCommercialChecking(),
            _ => otherwise(Value)
        };

    public void Match(Action onConsumerChecking,
        Action onConsumerSavings,
        Action onCommercialChecking,
        Action<string> otherwise)
    {
        if (this == ConsumerChecking) onConsumerChecking();
        else if (this == ConsumerSavings) onConsumerSavings();
        else if (this == CommercialChecking) onCommercialChecking();
        else otherwise(Value);
    }
}
