using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401Payment;

/// <summary>
/// The inputs of the UpdatePayments operation.
/// </summary>
public sealed record UpdatePaymentsRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that will update the resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the call that will update the resource. This should be the same call sid that was used to create payments resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public required string CallSid { get; init; }

    /// <summary>
    /// The SID of Payments session that needs to be updated.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^PK[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// A unique token that will be used to ensure that multiple API calls with the same information do not result in multiple transactions. This should be a unique string value per API call and can be a randomly generated.
    /// </summary>
    public required string IdempotencyKey { get; init; }

    /// <summary>
    /// Provide an absolute or relative URL to receive status updates regarding your Pay session. Read more about the <see href="https://www.twilio.com/docs/voice/api/payment-resource#statuscallback-update">Update</see> and <see href="https://www.twilio.com/docs/voice/api/payment-resource#statuscallback-cancelcomplete">Complete/Cancel</see> POST requests.
    /// </summary>
    [Format(FormatKind.Uri)]
    public required string StatusCallback { get; init; }

    /// <summary>
    /// The piece of payment information that you wish the caller to enter. Must be one of <c>payment-card-number</c>, <c>expiration-date</c>, <c>security-code</c>, <c>postal-code</c>, <c>bank-routing-number</c>, <c>bank-account-number</c>, or their <c>-matcher</c> variants for input confirmation when <c>RequireMatchingInputs</c> is enabled.
    /// </summary>
    public PaymentsEnumCapture? Capture { get; init; }

    /// <summary>
    /// Indicates whether the current payment session should be cancelled or completed. When <c>cancel</c> the payment session is cancelled. When <c>complete</c>, Twilio sends the payment information to the selected Pay Connector for processing.
    /// </summary>
    public PaymentsEnumStatus? Status { get; init; }
}
