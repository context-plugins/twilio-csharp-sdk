using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TrusthubV1EndUserApi;

/// <summary>
/// The inputs of the DeleteEndUser2 operation.
/// </summary>
public sealed record DeleteEndUser2Request
{
    /// <summary>
    /// The unique string created by Twilio to identify the End User resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IT[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
