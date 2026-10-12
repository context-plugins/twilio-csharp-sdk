using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The piece of payment information that you wish the caller to enter. Must be one of <c>payment-card-number</c>, <c>expiration-date</c>, <c>security-code</c>, <c>postal-code</c>, <c>bank-routing-number</c>, <c>bank-account-number</c>, or their <c>-matcher</c> variants for input confirmation when <c>RequireMatchingInputs</c> is enabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PaymentsEnumCapture>))]
public sealed record PaymentsEnumCapture : OpenStringEnum<PaymentsEnumCapture>
{
    private PaymentsEnumCapture(string value) : base(value)
    {
    }

    public static readonly PaymentsEnumCapture PaymentCardNumber = new("payment-card-number");

    public static readonly PaymentsEnumCapture ExpirationDate = new("expiration-date");

    public static readonly PaymentsEnumCapture SecurityCode = new("security-code");

    public static readonly PaymentsEnumCapture PostalCode = new("postal-code");

    public static readonly PaymentsEnumCapture BankRoutingNumber = new("bank-routing-number");

    public static readonly PaymentsEnumCapture BankAccountNumber = new("bank-account-number");

    public static readonly PaymentsEnumCapture PaymentCardNumberMatcher = new("payment-card-number-matcher");

    public static readonly PaymentsEnumCapture ExpirationDateMatcher = new("expiration-date-matcher");

    public static readonly PaymentsEnumCapture SecurityCodeMatcher = new("security-code-matcher");

    public static readonly PaymentsEnumCapture PostalCodeMatcher = new("postal-code-matcher");

    public TResult Match<TResult>(Func<TResult> onPaymentCardNumber,
        Func<TResult> onExpirationDate,
        Func<TResult> onSecurityCode,
        Func<TResult> onPostalCode,
        Func<TResult> onBankRoutingNumber,
        Func<TResult> onBankAccountNumber,
        Func<TResult> onPaymentCardNumberMatcher,
        Func<TResult> onExpirationDateMatcher,
        Func<TResult> onSecurityCodeMatcher,
        Func<TResult> onPostalCodeMatcher,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PaymentCardNumber => onPaymentCardNumber(),
            _ when this == ExpirationDate => onExpirationDate(),
            _ when this == SecurityCode => onSecurityCode(),
            _ when this == PostalCode => onPostalCode(),
            _ when this == BankRoutingNumber => onBankRoutingNumber(),
            _ when this == BankAccountNumber => onBankAccountNumber(),
            _ when this == PaymentCardNumberMatcher => onPaymentCardNumberMatcher(),
            _ when this == ExpirationDateMatcher => onExpirationDateMatcher(),
            _ when this == SecurityCodeMatcher => onSecurityCodeMatcher(),
            _ when this == PostalCodeMatcher => onPostalCodeMatcher(),
            _ => otherwise(Value)
        };

    public void Match(Action onPaymentCardNumber,
        Action onExpirationDate,
        Action onSecurityCode,
        Action onPostalCode,
        Action onBankRoutingNumber,
        Action onBankAccountNumber,
        Action onPaymentCardNumberMatcher,
        Action onExpirationDateMatcher,
        Action onSecurityCodeMatcher,
        Action onPostalCodeMatcher,
        Action<string> otherwise)
    {
        if (this == PaymentCardNumber) onPaymentCardNumber();
        else if (this == ExpirationDate) onExpirationDate();
        else if (this == SecurityCode) onSecurityCode();
        else if (this == PostalCode) onPostalCode();
        else if (this == BankRoutingNumber) onBankRoutingNumber();
        else if (this == BankAccountNumber) onBankAccountNumber();
        else if (this == PaymentCardNumberMatcher) onPaymentCardNumberMatcher();
        else if (this == ExpirationDateMatcher) onExpirationDateMatcher();
        else if (this == SecurityCodeMatcher) onSecurityCodeMatcher();
        else if (this == PostalCodeMatcher) onPostalCodeMatcher();
        else otherwise(Value);
    }
}
