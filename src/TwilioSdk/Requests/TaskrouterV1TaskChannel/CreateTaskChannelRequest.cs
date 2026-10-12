using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1TaskChannel;

/// <summary>
/// The inputs of the CreateTaskChannel operation.
/// </summary>
public sealed record CreateTaskChannelRequest
{
    /// <summary>
    /// The SID of the Workspace that the new Task Channel belongs to.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// A descriptive string that you create to describe the Task Channel. It can be up to 64 characters long.
    /// </summary>
    public required string FriendlyName { get; init; }

    /// <summary>
    /// An application-defined string that uniquely identifies the Task Channel, such as <c>voice</c> or <c>sms</c>.
    /// </summary>
    public required string UniqueName { get; init; }

    /// <summary>
    /// Whether the Task Channel should prioritize Workers that have been idle. If <c>true</c>, Workers that have been idle the longest are prioritized.
    /// </summary>
    public bool? ChannelOptimizedRouting { get; init; }
}
