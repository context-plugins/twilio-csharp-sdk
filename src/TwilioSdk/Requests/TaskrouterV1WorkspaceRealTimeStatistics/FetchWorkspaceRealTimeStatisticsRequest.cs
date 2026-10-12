using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1WorkspaceRealTimeStatistics;

/// <summary>
/// The inputs of the FetchWorkspaceRealTimeStatistics operation.
/// </summary>
public sealed record FetchWorkspaceRealTimeStatisticsRequest
{
    /// <summary>
    /// The SID of the Workspace to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// Only calculate real-time statistics on this TaskChannel. Can be the TaskChannel's SID or its <c>unique_name</c>, such as <c>voice</c>, <c>sms</c>, or <c>default</c>.
    /// </summary>
    public string? TaskChannel { get; init; }
}
