using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1TaskChannel;

/// <summary>
/// The inputs of the DeleteTaskChannel operation.
/// </summary>
public sealed record DeleteTaskChannelRequest
{
    /// <summary>
    /// The SID of the Workspace with the Task Channel to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The SID of the Task Channel resource to delete.
    /// </summary>
    public required string Sid { get; init; }
}
