using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1Workflow;

/// <summary>
/// The inputs of the FetchWorkflow operation.
/// </summary>
public sealed record FetchWorkflowRequest
{
    /// <summary>
    /// The SID of the Workspace with the Workflow to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The SID of the Workflow resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WW[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
