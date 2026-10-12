using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.StudioV1EngagementContext;

/// <summary>
/// The inputs of the FetchEngagementContext operation.
/// </summary>
public sealed record FetchEngagementContextRequest
{
    /// <summary>
    /// The SID of the Flow.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FW[0-9a-fA-F]{32}$")]
    public required string FlowSid { get; init; }

    /// <summary>
    /// The SID of the Engagement.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FN[0-9a-fA-F]{32}$")]
    public required string EngagementSid { get; init; }
}
