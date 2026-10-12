using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1WorkerChannel;

/// <summary>
/// The inputs of the UpdateWorkerChannel operation.
/// </summary>
public sealed record UpdateWorkerChannelRequest
{
    /// <summary>
    /// The SID of the Workspace with the WorkerChannel to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The SID of the Worker with the WorkerChannel to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WK[0-9a-fA-F]{32}$")]
    public required string WorkerSid { get; init; }

    /// <summary>
    /// The SID of the WorkerChannel to update.
    /// </summary>
    public required string Sid { get; init; }

    /// <summary>
    /// The total number of Tasks that the Worker should handle for the TaskChannel type. TaskRouter creates reservations for Tasks of this TaskChannel type up to the specified capacity. If the capacity is 0, no new reservations will be created.
    /// </summary>
    public int? Capacity { get; init; }

    /// <summary>
    /// Whether the WorkerChannel is available. Set to <c>false</c> to prevent the Worker from receiving any new Tasks of this TaskChannel type.
    /// </summary>
    public bool? Available { get; init; }
}
