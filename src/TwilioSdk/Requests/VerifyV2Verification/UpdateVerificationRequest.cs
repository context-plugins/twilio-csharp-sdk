using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.VerifyV2Verification;

/// <summary>
/// The inputs of the UpdateVerification operation.
/// </summary>
public sealed record UpdateVerificationRequest
{
    /// <summary>
    /// The SID of the verification <see href="https://www.twilio.com/docs/verify/api/service">Service</see> to update the resource from.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^VA[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Verification resource to update.
    /// </summary>
    public required string Sid { get; init; }

    /// <summary>
    /// The status of the verification. Can be: <c>pending</c>, <c>approved</c>, <c>canceled</c>, <c>max_attempts_reached</c>, <c>deleted</c>, <c>failed</c> or <c>expired</c>.
    /// </summary>
    public required VerificationEnumStatus Status { get; init; }
}
