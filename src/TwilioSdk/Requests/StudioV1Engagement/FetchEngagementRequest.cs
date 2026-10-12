using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.StudioV1Engagement;

/// <summary>
/// The inputs of the FetchEngagement operation.
/// </summary>
public sealed record FetchEngagementRequest
{
    /// <summary>
    /// The SID of the Flow.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FW[0-9a-fA-F]{32}$")]
    public required string FlowSid { get; init; }

    /// <summary>
    /// The SID of the Engagement resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FN[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
