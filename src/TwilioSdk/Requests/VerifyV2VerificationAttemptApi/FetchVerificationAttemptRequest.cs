using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.VerifyV2VerificationAttemptApi;

/// <summary>
/// The inputs of the FetchVerificationAttempt operation.
/// </summary>
public sealed record FetchVerificationAttemptRequest
{
    /// <summary>
    /// The unique SID identifier of a Verification Attempt
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^VL[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
