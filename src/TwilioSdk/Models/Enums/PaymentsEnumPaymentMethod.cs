using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Type of payment being captured. One of <c>credit-card</c> or <c>ach-debit</c>. The default value is <c>credit-card</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PaymentsEnumPaymentMethod>))]
public sealed record PaymentsEnumPaymentMethod : OpenStringEnum<PaymentsEnumPaymentMethod>
{
    private PaymentsEnumPaymentMethod(string value) : base(value)
    {
    }

    public static readonly PaymentsEnumPaymentMethod CreditCard = new("credit-card");

    public static readonly PaymentsEnumPaymentMethod AchDebit = new("ach-debit");

    public TResult Match<TResult>(Func<TResult> onCreditCard,
        Func<TResult> onAchDebit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreditCard => onCreditCard(),
            _ when this == AchDebit => onAchDebit(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreditCard, Action onAchDebit, Action<string> otherwise)
    {
        if (this == CreditCard) onCreditCard();
        else if (this == AchDebit) onAchDebit();
        else otherwise(Value);
    }
}
