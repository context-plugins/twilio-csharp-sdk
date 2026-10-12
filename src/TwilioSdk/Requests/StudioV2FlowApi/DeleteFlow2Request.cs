using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.StudioV2FlowApi;

/// <summary>
/// The inputs of the DeleteFlow2 operation.
/// </summary>
public sealed record DeleteFlow2Request
{
    /// <summary>
    /// The SID of the Flow resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FW[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
