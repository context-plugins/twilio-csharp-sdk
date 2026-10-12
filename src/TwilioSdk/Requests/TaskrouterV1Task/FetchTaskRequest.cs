using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1Task;

/// <summary>
/// The inputs of the FetchTask operation.
/// </summary>
public sealed record FetchTaskRequest
{
    /// <summary>
    /// The SID of the Workspace with the Task to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The SID of the Task resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WT[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
