using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401Payment;

/// <summary>
/// The inputs of the CreatePayments operation.
/// </summary>
public sealed record CreatePaymentsRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that will create the resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the call that will create the resource. Call leg associated with this sid is expected to provide payment information thru DTMF.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public required string CallSid { get; init; }

    /// <summary>
    /// A unique token that will be used to ensure that multiple API calls with the same information do not result in multiple transactions. This should be a unique string value per API call and can be a randomly generated.
    /// </summary>
    public required string IdempotencyKey { get; init; }

    /// <summary>
    /// Provide an absolute or relative URL to receive status updates regarding your Pay session. Read more about the <see href="https://www.twilio.com/docs/voice/api/payment-resource#statuscallback">expected StatusCallback values</see>
    /// </summary>
    [Format(FormatKind.Uri)]
    public required string StatusCallback { get; init; }

    /// <summary>
    /// Type of bank account if payment source is ACH. One of <c>consumer-checking</c>, <c>consumer-savings</c>, or <c>commercial-checking</c>. The default value is <c>consumer-checking</c>.
    /// </summary>
    public PaymentsEnumBankAccountType? BankAccountType { get; init; }

    /// <summary>
    /// A positive decimal value less than 1,000,000 to charge against the credit card or bank account. Default currency can be overwritten with <c>currency</c> field. Leave blank or set to 0 to tokenize.
    /// </summary>
    public double? ChargeAmount { get; init; }

    /// <summary>
    /// The currency of the <c>charge_amount</c>, formatted as <see href="http://www.iso.org/iso/home/standards/currency_codes.htm">ISO 4127</see> format. The default value is <c>USD</c> and all values allowed from the Pay Connector are accepted.
    /// </summary>
    public string? Currency { get; init; }

    /// <summary>
    /// The description can be used to provide more details regarding the transaction. This information is submitted along with the payment details to the Payment Connector which are then posted on the transactions.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// A list of inputs that should be accepted. Currently only <c>dtmf</c> is supported. All digits captured during a pay session are redacted from the logs.
    /// </summary>
    public string? Input { get; init; }

    /// <summary>
    /// A positive integer that is used to validate the length of the <c>PostalCode</c> inputted by the user. User must enter this many digits.
    /// </summary>
    public int? MinPostalCodeLength { get; init; }

    /// <summary>
    /// A single-level JSON object used to pass custom parameters to payment processors. (Required for ACH payments). The information that has to be included here depends on the &lt;Pay&gt; Connector. <see href="https://www.twilio.com/console/voice/pay-connectors">Read more</see>.
    /// </summary>
    public object? Parameter { get; init; }

    /// <summary>
    /// This is the unique name corresponding to the Pay Connector installed in the Twilio Add-ons. Learn more about <see href="https://www.twilio.com/console/voice/pay-connectors">&lt;Pay&gt; Connectors</see>. The default value is <c>Default</c>.
    /// </summary>
    public string? PaymentConnector { get; init; }

    /// <summary>
    /// Type of payment being captured. One of <c>credit-card</c> or <c>ach-debit</c>. The default value is <c>credit-card</c>.
    /// </summary>
    public PaymentsEnumPaymentMethod? PaymentMethod { get; init; }

    /// <summary>
    /// Indicates whether the credit card postal code (zip code) is a required piece of payment information that must be provided by the caller. The default is <c>true</c>.
    /// </summary>
    public bool? PostalCode { get; init; }

    /// <summary>
    /// Indicates whether the credit card security code is a required piece of payment information that must be provided by the caller. The default is <c>true</c>.
    /// </summary>
    public bool? SecurityCode { get; init; }

    /// <summary>
    /// The number of seconds that &lt;Pay&gt; should wait for the caller to press a digit between each subsequent digit, after the first one, before moving on to validate the digits captured. The default is <c>5</c>, maximum is <c>600</c>.
    /// </summary>
    public int? Timeout { get; init; }

    /// <summary>
    /// Indicates whether the payment method should be tokenized as a <c>one-time</c>, <c>reusable</c>, or <c>payment-method</c> token. The default value is <c>reusable</c>. Do not enter a charge amount when tokenizing. If a charge amount is entered, the payment method will be charged and not tokenized.
    /// </summary>
    public PaymentsEnumTokenType? TokenType { get; init; }

    /// <summary>
    /// Credit card types separated by space that Pay should accept. The default value is <c>visa mastercard amex</c>
    /// </summary>
    public string? ValidCardTypes { get; init; }

    /// <summary>
    /// A comma-separated list of payment information fields that require the caller to enter the same value twice for confirmation. Supported values are <c>payment-card-number</c>, <c>expiration-date</c>, <c>security-code</c>, and <c>postal-code</c>.
    /// </summary>
    public string? RequireMatchingInputs { get; init; }

    /// <summary>
    /// Whether to prompt the caller to confirm their payment information before submitting to the payment gateway. If <c>true</c>, the caller will hear the last 4 digits of their card or account number and must press 1 to confirm or 2 to cancel. Default is <c>false</c>.
    /// </summary>
    public Confirmation? Confirmation { get; init; }
}
