using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.TaskrouterV1TaskQueue;

/// <summary>
/// The inputs of the CreateTaskQueue operation.
/// </summary>
public sealed record CreateTaskQueueRequest
{
    /// <summary>
    /// The SID of the Workspace that the new TaskQueue belongs to.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// A descriptive string that you create to describe the TaskQueue. For example <c>Support-Tier 1</c>, <c>Sales</c>, or <c>Escalation</c>.
    /// </summary>
    public required string FriendlyName { get; init; }

    /// <summary>
    /// A string that describes the Worker selection criteria for any Tasks that enter the TaskQueue. For example, <c>'"language" == "spanish"'</c>. The default value is <c>1==1</c>. If this value is empty, Tasks will wait in the TaskQueue until they are deleted or moved to another TaskQueue. For more information about Worker selection, see <see href="https://www.twilio.com/docs/taskrouter/api/taskqueues#target-workers">Describing Worker selection criteria</see>.
    /// </summary>
    public string? TargetWorkers { get; init; }

    /// <summary>
    /// The maximum number of Workers to reserve for the assignment of a Task in the queue. Can be an integer between 1 and 50, inclusive and defaults to 1.
    /// </summary>
    public int? MaxReservedWorkers { get; init; }

    /// <summary>
    /// How Tasks will be assigned to Workers. Set this parameter to <c>LIFO</c> to assign most recently created Task first or <c>FIFO</c> to assign the oldest Task. Default is FIFO. <see href="https://www.twilio.com/docs/taskrouter/queue-ordering-last-first-out-lifo">Click here</see> to learn more.
    /// </summary>
    public TaskQueueEnumTaskOrder? TaskOrder { get; init; }

    /// <summary>
    /// The SID of the Activity to assign Workers when a task is reserved for them.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WA[0-9a-fA-F]{32}$")]
    public string? ReservationActivitySid { get; init; }

    /// <summary>
    /// The SID of the Activity to assign Workers when a task is assigned to them.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WA[0-9a-fA-F]{32}$")]
    public string? AssignmentActivitySid { get; init; }
}
