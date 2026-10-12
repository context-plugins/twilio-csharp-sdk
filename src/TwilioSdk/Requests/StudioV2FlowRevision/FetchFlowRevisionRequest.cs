using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.StudioV2FlowRevision;

/// <summary>
/// The inputs of the FetchFlowRevision operation.
/// </summary>
public sealed record FetchFlowRevisionRequest
{
    /// <summary>
    /// The SID of the Flow resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FW[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// Specific Revision number or can be <c>LatestPublished</c> and <c>LatestRevision</c>.
    /// </summary>
    public required string Revision { get; init; }
}
