using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.TaskrouterV1WorkspaceApi;

/// <summary>
/// The inputs of the CreateWorkspace operation.
/// </summary>
public sealed record CreateWorkspaceRequest
{
    /// <summary>
    /// A descriptive string that you create to describe the Workspace resource. It can be up to 64 characters long. For example: <c>Customer Support</c> or <c>2014 Election Campaign</c>.
    /// </summary>
    public required string FriendlyName { get; init; }

    /// <summary>
    /// The URL we should call when an event occurs. If provided, the Workspace will publish events to this URL, for example, to collect data for reporting. See <see href="https://www.twilio.com/docs/taskrouter/api/event">Workspace Events</see> for more information. This parameter supports Twilio's <see href="https://www.twilio.com/docs/usage/webhooks/webhooks-connection-overrides">Webhooks (HTTP callbacks) Connection Overrides</see>.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? EventCallbackUrl { get; init; }

    /// <summary>
    /// The list of Workspace events for which to call event_callback_url. For example, if <c>EventsFilter=task.created, task.canceled, worker.activity.update</c>, then TaskRouter will call event_callback_url only when a task is created, canceled, or a Worker activity is updated.
    /// </summary>
    public string? EventsFilter { get; init; }

    /// <summary>
    /// Whether to enable multi-tasking. Can be: <c>true</c> to enable multi-tasking, or <c>false</c> to disable it. However, all workspaces should be created as multi-tasking. The default is <c>true</c>. Multi-tasking allows Workers to handle multiple Tasks simultaneously. When enabled (<c>true</c>), each Worker can receive parallel reservations up to the per-channel maximums defined in the Workers section. In single-tasking mode (legacy mode), each Worker will only receive a new reservation when the previous task is completed. Learn more at <see href="https://www.twilio.com/docs/taskrouter/multitasking">Multitasking</see>.
    /// </summary>
    public bool? MultiTaskEnabled { get; init; }

    /// <summary>
    /// An available template name. Can be: <c>NONE</c> or <c>FIFO</c> and the default is <c>NONE</c>. Pre-configures the Workspace with the Workflow and Activities specified in the template. <c>NONE</c> will create a Workspace with only a set of default activities. <c>FIFO</c> will configure TaskRouter with a set of default activities and a single TaskQueue for first-in, first-out distribution, which can be useful when you are getting started with TaskRouter.
    /// </summary>
    public string? Template { get; init; }

    /// <summary>
    /// The type of TaskQueue to prioritize when Workers are receiving Tasks from both types of TaskQueues. Can be: <c>LIFO</c> or <c>FIFO</c> and the default is <c>FIFO</c>. For more information, see <see href="https://www.twilio.com/docs/taskrouter/queue-ordering-last-first-out-lifo">Queue Ordering</see>.
    /// </summary>
    public WorkspaceEnumQueueOrder? PrioritizeQueueOrder { get; init; }
}
