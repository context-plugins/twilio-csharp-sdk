using System;
using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1Task;

/// <summary>
/// The inputs of the CreateTask operation.
/// </summary>
public sealed record CreateTaskRequest
{
    /// <summary>
    /// The SID of the Workspace that the new Task belongs to.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The amount of time in seconds the new task can live before being assigned. Can be up to a maximum of 2 weeks (1,209,600 seconds). The default value is 24 hours (86,400 seconds). On timeout, the <c>task.canceled</c> event will fire with description <c>Task TTL Exceeded</c>.
    /// </summary>
    public int? Timeout { get; init; }

    /// <summary>
    /// The priority to assign the new task and override the default. When supplied, the new Task will have this priority unless it matches a Workflow Target with a Priority set. When not supplied, the new Task will have the priority of the matching Workflow Target. Value can be 0 to 2^31^ (2,147,483,647).
    /// </summary>
    public int? Priority { get; init; }

    /// <summary>
    /// When MultiTasking is enabled, specify the TaskChannel by passing either its <c>unique_name</c> or <c>sid</c>. Default value is <c>default</c>.
    /// </summary>
    public string? TaskChannel { get; init; }

    /// <summary>
    /// The SID of the Workflow that you would like to handle routing for the new Task. If there is only one Workflow defined for the Workspace that you are posting the new task to, this parameter is optional.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WW[0-9a-fA-F]{32}$")]
    public string? WorkflowSid { get; init; }

    /// <summary>
    /// A JSON string with the attributes of the new task. This value is passed to the Workflow's <c>assignment_callback_url</c> when the Task is assigned to a Worker. For example: <c>{ "task_type": "call", "twilio_call_sid": "CAxxx", "customer_ticket_number": "12345" }</c>.
    /// </summary>
    public string? Attributes { get; init; }

    /// <summary>
    /// The virtual start time to assign the new task and override the default. When supplied, the new task will have this virtual start time. When not supplied, the new task will have the virtual start time equal to <c>date_created</c>. Value can't be in the future or before the year of 1900.
    /// </summary>
    public DateTimeOffset? VirtualStartTime { get; init; }

    /// <summary>
    /// A SID of a Worker, Queue, or Workflow to route a Task to
    /// </summary>
    public string? RoutingTarget { get; init; }

    /// <summary>
    /// A boolean that indicates if the Task should respect a Worker's capacity and availability during assignment. This field can only be used when the <c>RoutingTarget</c> field is set to a Worker SID. By setting <c>IgnoreCapacity</c> to a value of <c>true</c>, <c>1</c>, or <c>yes</c>, the Task will be routed to the Worker without respecting their capacity and availability. Any other value will enforce the Worker's capacity and availability. The default value of <c>IgnoreCapacity</c> is <c>true</c> when the <c>RoutingTarget</c> is set to a Worker SID.
    /// </summary>
    public string? IgnoreCapacity { get; init; }

    /// <summary>
    /// The SID of the TaskQueue in which the Task belongs
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WQ[0-9a-fA-F]{32}$")]
    public string? TaskQueueSid { get; init; }
}
