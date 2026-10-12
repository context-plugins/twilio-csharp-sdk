using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.TaskrouterV1WorkspaceApi;

/// <summary>
/// The inputs of the UpdateWorkspace operation.
/// </summary>
public sealed record UpdateWorkspaceRequest
{
    /// <summary>
    /// The SID of the Workspace resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// The SID of the Activity that will be used when new Workers are created in the Workspace.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WA[0-9a-fA-F]{32}$")]
    public string? DefaultActivitySid { get; init; }

    /// <summary>
    /// The URL we should call when an event occurs. See <see href="https://www.twilio.com/docs/taskrouter/api/event">Workspace Events</see> for more information. This parameter supports Twilio's <see href="https://www.twilio.com/docs/usage/webhooks/webhooks-connection-overrides">Webhooks (HTTP callbacks) Connection Overrides</see>.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? EventCallbackUrl { get; init; }

    /// <summary>
    /// The list of Workspace events for which to call event_callback_url. For example if <c>EventsFilter=task.created,task.canceled,worker.activity.update</c>, then TaskRouter will call event_callback_url only when a task is created, canceled, or a Worker activity is updated.
    /// </summary>
    public string? EventsFilter { get; init; }

    /// <summary>
    /// A descriptive string that you create to describe the Workspace resource. For example: <c>Sales Call Center</c> or <c>Customer Support Team</c>.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// Whether to enable multi-tasking. Can be: <c>true</c> to enable multi-tasking, or <c>false</c> to disable it. However, all workspaces should be maintained as multi-tasking. There is no default when omitting this parameter. A multi-tasking Workspace can't be updated to single-tasking unless it is not a Flex Project and another (legacy) single-tasking Workspace exists. Multi-tasking allows Workers to handle multiple Tasks simultaneously. In multi-tasking mode, each Worker can receive parallel reservations up to the per-channel maximums defined in the Workers section. In single-tasking mode (legacy mode), each Worker will only receive a new reservation when the previous task is completed. Learn more at <see href="https://www.twilio.com/docs/taskrouter/multitasking">Multitasking</see>.
    /// </summary>
    public bool? MultiTaskEnabled { get; init; }

    /// <summary>
    /// The SID of the Activity that will be assigned to a Worker when a Task reservation times out without a response.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WA[0-9a-fA-F]{32}$")]
    public string? TimeoutActivitySid { get; init; }

    /// <summary>
    /// The type of TaskQueue to prioritize when Workers are receiving Tasks from both types of TaskQueues. Can be: <c>LIFO</c> or <c>FIFO</c> and the default is <c>FIFO</c>. For more information, see <see href="https://www.twilio.com/docs/taskrouter/queue-ordering-last-first-out-lifo">Queue Ordering</see>.
    /// </summary>
    public WorkspaceEnumQueueOrder? PrioritizeQueueOrder { get; init; }
}
