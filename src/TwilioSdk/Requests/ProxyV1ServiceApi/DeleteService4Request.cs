using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ProxyV1ServiceApi;

/// <summary>
/// The inputs of the DeleteService4 operation.
/// </summary>
public sealed record DeleteService4Request
{
    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Service resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KS[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
