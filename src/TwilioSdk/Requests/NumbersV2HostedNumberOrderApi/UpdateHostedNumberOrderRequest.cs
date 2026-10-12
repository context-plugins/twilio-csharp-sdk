using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.NumbersV2HostedNumberOrderApi;

/// <summary>
/// The inputs of the UpdateHostedNumberOrder operation.
/// </summary>
public sealed record UpdateHostedNumberOrderRequest
{
    /// <summary>
    /// The SID of the HostedNumberOrder resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^HR[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// Status of this resource. It can hold one of the values: 1. Twilio Processing 2. Received, 3. Pending LOA, 4. Carrier Processing, 5. Completed, 6. Action Required, 7. Failed. See the <see href="https://www.twilio.com/docs/phone-numbers/hosted-numbers/hosted-numbers-api/hosted-number-order-resource#status-values">HostedNumberOrders Status Values</see> section for more information on each of these statuses.
    /// </summary>
    public required DependentOrderEnumStatus Status { get; init; }

    /// <summary>
    /// The number of seconds to wait before initiating the ownership verification call. Can be a value between 0 and 60, inclusive.
    /// </summary>
    public int? VerificationCallDelay { get; init; }

    /// <summary>
    /// The numerical extension to dial when making the ownership verification call.
    /// </summary>
    public string? VerificationCallExtension { get; init; }
}
