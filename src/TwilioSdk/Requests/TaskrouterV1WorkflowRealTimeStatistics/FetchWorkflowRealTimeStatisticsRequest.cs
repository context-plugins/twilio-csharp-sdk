using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1WorkflowRealTimeStatistics;

/// <summary>
/// The inputs of the FetchWorkflowRealTimeStatistics operation.
/// </summary>
public sealed record FetchWorkflowRealTimeStatisticsRequest
{
    /// <summary>
    /// The SID of the Workspace with the Workflow to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// Returns the list of Tasks that are being controlled by the Workflow with the specified SID value.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WW[0-9a-fA-F]{32}$")]
    public required string WorkflowSid { get; init; }

    /// <summary>
    /// Only calculate real-time statistics on this TaskChannel. Can be the TaskChannel's SID or its <c>unique_name</c>, such as <c>voice</c>, <c>sms</c>, or <c>default</c>.
    /// </summary>
    public string? TaskChannel { get; init; }
}
