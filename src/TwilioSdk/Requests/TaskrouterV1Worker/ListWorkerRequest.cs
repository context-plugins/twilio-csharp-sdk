using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.TaskrouterV1Worker;

/// <summary>
/// The inputs of the ListWorker operation.
/// </summary>
public sealed record ListWorkerRequest
{
    /// <summary>
    /// The SID of the Workspace with the Workers to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The <c>activity_name</c> of the Worker resources to read.
    /// </summary>
    public string? ActivityName { get; init; }

    /// <summary>
    /// The <c>activity_sid</c> of the Worker resources to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WA[0-9a-fA-F]{32}$")]
    public string? ActivitySid { get; init; }

    /// <summary>
    /// Whether to return only Worker resources that are available or unavailable. Can be <c>true</c>, <c>1</c>, or <c>yes</c> to return Worker resources that are available, and <c>false</c>, or any value returns the Worker resources that are not available.
    /// </summary>
    public string? Available { get; init; }

    /// <summary>
    /// The <c>friendly_name</c> of the Worker resources to read.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// Filter by Workers that would match an expression. In addition to fields in the workers' attributes, the expression can include the following worker fields: <c>sid</c>, <c>friendly_name</c>, <c>activity_sid</c>, or <c>activity_name</c>
    /// </summary>
    public string? TargetWorkersExpression { get; init; }

    /// <summary>
    /// The <c>friendly_name</c> of the TaskQueue that the Workers to read are eligible for.
    /// </summary>
    public string? TaskQueueName { get; init; }

    /// <summary>
    /// The SID of the TaskQueue that the Workers to read are eligible for.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WQ[0-9a-fA-F]{32}$")]
    public string? TaskQueueSid { get; init; }

    /// <summary>
    /// Sorting parameter for Workers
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
