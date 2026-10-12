using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1TaskChannel;

/// <summary>
/// The inputs of the UpdateTaskChannel operation.
/// </summary>
public sealed record UpdateTaskChannelRequest
{
    /// <summary>
    /// The SID of the Workspace with the Task Channel to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The SID of the Task Channel resource to update.
    /// </summary>
    public required string Sid { get; init; }

    /// <summary>
    /// A descriptive string that you create to describe the Task Channel. It can be up to 64 characters long.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// Whether the TaskChannel should prioritize Workers that have been idle. If <c>true</c>, Workers that have been idle the longest are prioritized.
    /// </summary>
    public bool? ChannelOptimizedRouting { get; init; }
}
