using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.VerifyV2Verification;

/// <summary>
/// The inputs of the FetchVerification operation.
/// </summary>
public sealed record FetchVerificationRequest
{
    /// <summary>
    /// The SID of the verification <see href="https://www.twilio.com/docs/verify/api/service">Service</see> to fetch the resource from.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^VA[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Verification resource to fetch.
    /// </summary>
    public required string Sid { get; init; }
}
