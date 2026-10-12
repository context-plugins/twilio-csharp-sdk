using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1TollfreeVerificationApi;

/// <summary>
/// The inputs of the FetchTollfreeVerification operation.
/// </summary>
public sealed record FetchTollfreeVerificationRequest
{
    /// <summary>
    /// A unique string identifying a Tollfree Verification.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^HH[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
