using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1Worker;

/// <summary>
/// The inputs of the FetchWorker operation.
/// </summary>
public sealed record FetchWorkerRequest
{
    /// <summary>
    /// The SID of the Workspace with the Worker to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The SID of the Worker resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WK[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
