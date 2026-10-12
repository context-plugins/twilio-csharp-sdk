using System;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.TaskrouterV1Task;

/// <summary>
/// The inputs of the UpdateTask operation.
/// </summary>
public sealed record UpdateTaskRequest
{
    /// <summary>
    /// The SID of the Workspace with the Task to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The SID of the Task resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WT[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// If provided, applies this mutation if (and only if) the <see href="https://developer.mozilla.org/en-US/docs/Web/HTTP/Headers/ETag">ETag</see> header of the Task matches the provided value. This matches the semantics of (and is implemented with) the HTTP <see href="https://developer.mozilla.org/en-US/docs/Web/HTTP/Headers/If-Match">If-Match header</see>.
    /// </summary>
    public string? IfMatch { get; init; }

    /// <summary>
    /// The JSON string that describes the custom attributes of the task.
    /// </summary>
    public string? Attributes { get; init; }

    /// <summary>
    /// The current status of the Task's assignment. Can be: <c>pending</c>, <c>reserved</c>, <c>assigned</c>, <c>canceled</c>, <c>wrapping</c>, or <c>completed</c>.
    /// </summary>
    public TaskEnumStatus? AssignmentStatus { get; init; }

    /// <summary>
    /// The reason that the Task was canceled or completed. This parameter is required only if the Task is canceled or completed. Setting this value queues the task for deletion and logs the reason.
    /// </summary>
    public string? Reason { get; init; }

    /// <summary>
    /// The Task's new priority value. When supplied, the Task takes on the specified priority unless it matches a Workflow Target with a Priority set. Value can be 0 to 2^31^ (2,147,483,647).
    /// </summary>
    public int? Priority { get; init; }

    /// <summary>
    /// When MultiTasking is enabled, specify the TaskChannel with the task to update. Can be the TaskChannel's SID or its <c>unique_name</c>, such as <c>voice</c>, <c>sms</c>, or <c>default</c>.
    /// </summary>
    public string? TaskChannel { get; init; }

    /// <summary>
    /// The task's new virtual start time value. When supplied, the Task takes on the specified virtual start time. Value can't be in the future or before the year of 1900.
    /// </summary>
    public DateTimeOffset? VirtualStartTime { get; init; }
}
