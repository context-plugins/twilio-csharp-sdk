using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1TollfreeVerificationApi;

/// <summary>
/// The inputs of the DeleteTollfreeVerification operation.
/// </summary>
public sealed record DeleteTollfreeVerificationRequest
{
    /// <summary>
    /// The unique string to identify Tollfree Verification.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^HH[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
