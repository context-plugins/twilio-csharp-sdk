using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV1WebChannelApi;

/// <summary>
/// The inputs of the FetchWebChannel operation.
/// </summary>
public sealed record FetchWebChannelRequest
{
    /// <summary>
    /// The SID of the WebChannel resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CH[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
