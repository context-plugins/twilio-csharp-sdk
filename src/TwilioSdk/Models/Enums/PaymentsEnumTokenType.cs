using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Indicates whether the payment method should be tokenized as a <c>one-time</c>, <c>reusable</c>, or <c>payment-method</c> token. The default value is <c>reusable</c>. Do not enter a charge amount when tokenizing. If a charge amount is entered, the payment method will be charged and not tokenized.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PaymentsEnumTokenType>))]
public sealed record PaymentsEnumTokenType : OpenStringEnum<PaymentsEnumTokenType>
{
    private PaymentsEnumTokenType(string value) : base(value)
    {
    }

    public static readonly PaymentsEnumTokenType OneTime = new("one-time");

    public static readonly PaymentsEnumTokenType Reusable = new("reusable");

    public static readonly PaymentsEnumTokenType PaymentMethod = new("payment-method");

    public TResult Match<TResult>(Func<TResult> onOneTime,
        Func<TResult> onReusable,
        Func<TResult> onPaymentMethod,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OneTime => onOneTime(),
            _ when this == Reusable => onReusable(),
            _ when this == PaymentMethod => onPaymentMethod(),
            _ => otherwise(Value)
        };

    public void Match(Action onOneTime, Action onReusable, Action onPaymentMethod, Action<string> otherwise)
    {
        if (this == OneTime) onOneTime();
        else if (this == Reusable) onReusable();
        else if (this == PaymentMethod) onPaymentMethod();
        else otherwise(Value);
    }
}
