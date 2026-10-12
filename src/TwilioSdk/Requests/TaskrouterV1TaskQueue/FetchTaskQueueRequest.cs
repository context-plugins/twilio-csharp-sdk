using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1TaskQueue;

/// <summary>
/// The inputs of the FetchTaskQueue operation.
/// </summary>
public sealed record FetchTaskQueueRequest
{
    /// <summary>
    /// The SID of the Workspace with the TaskQueue to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The SID of the TaskQueue resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WQ[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
