using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1Worker;

/// <summary>
/// The inputs of the CreateWorker operation.
/// </summary>
public sealed record CreateWorkerRequest
{
    /// <summary>
    /// The SID of the Workspace that the new Worker belongs to.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// A descriptive string that you create to describe the new Worker. It can be up to 64 characters long.
    /// </summary>
    public required string FriendlyName { get; init; }

    /// <summary>
    /// The SID of a valid Activity that will describe the new Worker's initial state. See <see href="https://www.twilio.com/docs/taskrouter/api/activity">Activities</see> for more information. If not provided, the new Worker's initial state is the <c>default_activity_sid</c> configured on the Workspace.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WA[0-9a-fA-F]{32}$")]
    public string? ActivitySid { get; init; }

    /// <summary>
    /// A valid JSON string that describes the new Worker. For example: <c>{ "email": "Bob@example.com", "phone": "+5095551234" }</c>. This data is passed to the <c>assignment_callback_url</c> when TaskRouter assigns a Task to the Worker. Defaults to {}.
    /// </summary>
    public string? Attributes { get; init; }
}
