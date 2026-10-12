using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.StudioV1FlowApi;

/// <summary>
/// The inputs of the FetchFlow operation.
/// </summary>
public sealed record FetchFlowRequest
{
    /// <summary>
    /// The SID of the Flow resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FW[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
