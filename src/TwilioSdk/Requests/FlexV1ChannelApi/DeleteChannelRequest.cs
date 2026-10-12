using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV1ChannelApi;

/// <summary>
/// The inputs of the DeleteChannel operation.
/// </summary>
public sealed record DeleteChannelRequest
{
    /// <summary>
    /// The SID of the Flex chat channel resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CH[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
