using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.V2ShortCodeApplications;

/// <summary>
/// The inputs of the FetchShortCodeApplication operation.
/// </summary>
public sealed record FetchShortCodeApplicationRequest
{
    /// <summary>
    /// The unique string that identifies the Short Code Application resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WF[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
