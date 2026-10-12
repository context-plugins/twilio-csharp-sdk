using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.TaskrouterV1TaskQueue;

/// <summary>
/// The inputs of the ListTaskQueue operation.
/// </summary>
public sealed record ListTaskQueueRequest
{
    /// <summary>
    /// The SID of the Workspace with the TaskQueue to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The <c>friendly_name</c> of the TaskQueue resources to read.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// The attributes of the Workers to read. Returns the TaskQueues with Workers that match the attributes specified in this parameter.
    /// </summary>
    public string? EvaluateWorkerAttributes { get; init; }

    /// <summary>
    /// The SID of the Worker with the TaskQueue resources to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WK[0-9a-fA-F]{32}$")]
    public string? WorkerSid { get; init; }

    /// <summary>
    /// Sorting parameter for TaskQueues
    /// </summary>
    public string? Ordering { get; init; }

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
