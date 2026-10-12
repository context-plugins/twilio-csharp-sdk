using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.VerifyV2ServiceApi;

/// <summary>
/// The inputs of the FetchService2 operation.
/// </summary>
public sealed record FetchService2Request
{
    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Verification Service resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^VA[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
