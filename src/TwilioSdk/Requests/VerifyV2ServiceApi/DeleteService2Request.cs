using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.VerifyV2ServiceApi;

/// <summary>
/// The inputs of the DeleteService2 operation.
/// </summary>
public sealed record DeleteService2Request
{
    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Verification Service resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^VA[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
