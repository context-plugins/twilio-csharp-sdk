using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1Activity;

/// <summary>
/// The inputs of the CreateActivity operation.
/// </summary>
public sealed record CreateActivityRequest
{
    /// <summary>
    /// The SID of the Workspace that the new Activity belongs to.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// A descriptive string that you create to describe the Activity resource. It can be up to 64 characters long. These names are used to calculate and expose statistics about Workers, and provide visibility into the state of each Worker. Examples of friendly names include: <c>on-call</c>, <c>break</c>, and <c>email</c>.
    /// </summary>
    public required string FriendlyName { get; init; }

    /// <summary>
    /// Whether the Worker should be eligible to receive a Task when it occupies the Activity. A value of <c>true</c>, <c>1</c>, or <c>yes</c> specifies the Activity is available. All other values specify that it is not. The value cannot be changed after the Activity is created.
    /// </summary>
    public bool? Available { get; init; }
}
