using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1WorkerChannel;

/// <summary>
/// The inputs of the FetchWorkerChannel operation.
/// </summary>
public sealed record FetchWorkerChannelRequest
{
    /// <summary>
    /// The SID of the Workspace with the WorkerChannel to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The SID of the Worker with the WorkerChannel to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WK[0-9a-fA-F]{32}$")]
    public required string WorkerSid { get; init; }

    /// <summary>
    /// The SID of the WorkerChannel to fetch.
    /// </summary>
    public required string Sid { get; init; }
}
