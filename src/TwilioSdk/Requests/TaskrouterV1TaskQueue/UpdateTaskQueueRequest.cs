using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.TaskrouterV1TaskQueue;

/// <summary>
/// The inputs of the UpdateTaskQueue operation.
/// </summary>
public sealed record UpdateTaskQueueRequest
{
    /// <summary>
    /// The SID of the Workspace with the TaskQueue to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The SID of the TaskQueue resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WQ[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// A descriptive string that you create to describe the TaskQueue. For example <c>Support-Tier 1</c>, <c>Sales</c>, or <c>Escalation</c>.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// A string describing the Worker selection criteria for any Tasks that enter the TaskQueue. For example '"language" == "spanish"' If no TargetWorkers parameter is provided, Tasks will wait in the queue until they are either deleted or moved to another queue. Additional examples on how to describing Worker selection criteria below.
    /// </summary>
    public string? TargetWorkers { get; init; }

    /// <summary>
    /// The SID of the Activity to assign Workers when a task is reserved for them.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WA[0-9a-fA-F]{32}$")]
    public string? ReservationActivitySid { get; init; }

    /// <summary>
    /// The SID of the Activity to assign Workers when a task is assigned for them.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WA[0-9a-fA-F]{32}$")]
    public string? AssignmentActivitySid { get; init; }

    /// <summary>
    /// The maximum number of Workers to create reservations for the assignment of a task while in the queue. Maximum of 50.
    /// </summary>
    public int? MaxReservedWorkers { get; init; }

    /// <summary>
    /// How Tasks will be assigned to Workers. Set this parameter to <c>LIFO</c> to assign most recently created Task first or <c>FIFO</c> to assign the oldest Task. Default is FIFO. <see href="https://www.twilio.com/docs/taskrouter/queue-ordering-last-first-out-lifo">Click here</see> to learn more.
    /// </summary>
    public TaskQueueEnumTaskOrder? TaskOrder { get; init; }
}
