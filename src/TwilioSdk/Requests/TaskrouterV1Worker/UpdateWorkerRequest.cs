using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1Worker;

/// <summary>
/// The inputs of the UpdateWorker operation.
/// </summary>
public sealed record UpdateWorkerRequest
{
    /// <summary>
    /// The SID of the Workspace with the Worker to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The SID of the Worker resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WK[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// The If-Match HTTP request header
    /// </summary>
    public string? IfMatch { get; init; }

    /// <summary>
    /// The SID of a valid Activity that will describe the Worker's initial state. See <see href="https://www.twilio.com/docs/taskrouter/api/activity">Activities</see> for more information.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WA[0-9a-fA-F]{32}$")]
    public string? ActivitySid { get; init; }

    /// <summary>
    /// The JSON string that describes the Worker. For example: <c>{ "email": "Bob@example.com", "phone": "+5095551234" }</c>. This data is passed to the <c>assignment_callback_url</c> when TaskRouter assigns a Task to the Worker. Defaults to {}.
    /// </summary>
    public string? Attributes { get; init; }

    /// <summary>
    /// A descriptive string that you create to describe the Worker. It can be up to 64 characters long.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// Whether to reject the Worker's pending reservations. This option is only valid if the Worker's new <see href="https://www.twilio.com/docs/taskrouter/api/activity">Activity</see> resource has its <c>availability</c> property set to <c>False</c>.
    /// </summary>
    public bool? RejectPendingReservations { get; init; }
}
