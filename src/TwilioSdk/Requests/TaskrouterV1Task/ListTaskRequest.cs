using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.TaskrouterV1Task;

/// <summary>
/// The inputs of the ListTask operation.
/// </summary>
public sealed record ListTaskRequest
{
    /// <summary>
    /// The SID of the Workspace with the Tasks to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The priority value of the Tasks to read. Returns the list of all Tasks in the Workspace with the specified priority.
    /// </summary>
    public int? Priority { get; init; }

    /// <summary>
    /// The <c>assignment_status</c> of the Tasks you want to read. Can be: <c>pending</c>, <c>reserved</c>, <c>assigned</c>, <c>canceled</c>, <c>wrapping</c>, or <c>completed</c>. Returns all Tasks in the Workspace with the specified <c>assignment_status</c>.
    /// </summary>
    public IReadOnlyList<string>? AssignmentStatus { get; init; }

    /// <summary>
    /// The SID of the Workflow with the Tasks to read. Returns the Tasks controlled by the Workflow identified by this SID.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WW[0-9a-fA-F]{32}$")]
    public string? WorkflowSid { get; init; }

    /// <summary>
    /// The friendly name of the Workflow with the Tasks to read. Returns the Tasks controlled by the Workflow identified by this friendly name.
    /// </summary>
    public string? WorkflowName { get; init; }

    /// <summary>
    /// The SID of the TaskQueue with the Tasks to read. Returns the Tasks waiting in the TaskQueue identified by this SID.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WQ[0-9a-fA-F]{32}$")]
    public string? TaskQueueSid { get; init; }

    /// <summary>
    /// The <c>friendly_name</c> of the TaskQueue with the Tasks to read. Returns the Tasks waiting in the TaskQueue identified by this friendly name.
    /// </summary>
    public string? TaskQueueName { get; init; }

    /// <summary>
    /// The attributes of the Tasks to read. Returns the Tasks that match the attributes specified in this parameter.
    /// </summary>
    public string? EvaluateTaskAttributes { get; init; }

    /// <summary>
    /// A SID of a Worker, Queue, or Workflow to route a Task to
    /// </summary>
    public string? RoutingTarget { get; init; }

    /// <summary>
    /// How to order the returned Task resources. By default, Tasks are sorted by ascending DateCreated. This value is specified as: <c>Attribute:Order</c>, where <c>Attribute</c> can be either <c>DateCreated</c>, <c>Priority</c>, or <c>VirtualStartTime</c> and <c>Order</c> can be either <c>asc</c> or <c>desc</c>. For example, <c>Priority:desc</c> returns Tasks ordered in descending order of their Priority. Pairings of sort orders can be specified in a comma-separated list such as <c>Priority:desc,DateCreated:asc</c>, which returns the Tasks in descending Priority order and ascending DateCreated Order. The only ordering pairing not allowed is DateCreated and VirtualStartTime.
    /// </summary>
    public string? Ordering { get; init; }

    /// <summary>
    /// Whether to read Tasks with Add-ons. If <c>true</c>, returns only Tasks with Add-ons. If <c>false</c>, returns only Tasks without Add-ons.
    /// </summary>
    public bool? HasAddons { get; init; }

    /// <summary>
    /// How many resources to return in each list page. The default is 50, and the maximum is 1000.
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public long? PageSize { get; init; }

    /// <summary>
    /// The page index. This value is simply for client state.
    /// </summary>
    [Minimum(0)]
    public int? Page { get; init; }

    /// <summary>
    /// The page token. This is provided by the API.
    /// </summary>
    public string? PageToken { get; init; }
}
