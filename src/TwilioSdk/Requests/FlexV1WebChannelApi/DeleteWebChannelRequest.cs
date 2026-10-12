using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV1WebChannelApi;

/// <summary>
/// The inputs of the DeleteWebChannel operation.
/// </summary>
public sealed record DeleteWebChannelRequest
{
    /// <summary>
    /// The SID of the WebChannel resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CH[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
