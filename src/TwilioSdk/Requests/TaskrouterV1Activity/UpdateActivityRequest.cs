using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1Activity;

/// <summary>
/// The inputs of the UpdateActivity operation.
/// </summary>
public sealed record UpdateActivityRequest
{
    /// <summary>
    /// The SID of the Workspace with the Activity resources to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The SID of the Activity resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WA[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// A descriptive string that you create to describe the Activity resource. It can be up to 64 characters long. These names are used to calculate and expose statistics about Workers, and provide visibility into the state of each Worker. Examples of friendly names include: <c>on-call</c>, <c>break</c>, and <c>email</c>.
    /// </summary>
    public string? FriendlyName { get; init; }
}
