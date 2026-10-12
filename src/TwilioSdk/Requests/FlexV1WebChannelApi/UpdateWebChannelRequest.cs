using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.FlexV1WebChannelApi;

/// <summary>
/// The inputs of the UpdateWebChannel operation.
/// </summary>
public sealed record UpdateWebChannelRequest
{
    /// <summary>
    /// The SID of the WebChannel resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CH[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    public WebChannelEnumChatStatus? ChatStatus { get; init; }

    /// <summary>
    /// The post-engagement data.
    /// </summary>
    public string? PostEngagementData { get; init; }
}
