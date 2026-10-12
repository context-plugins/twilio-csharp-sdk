using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1WorkersRealTimeStatistics;

/// <summary>
/// The inputs of the FetchWorkersRealTimeStatistics operation.
/// </summary>
public sealed record FetchWorkersRealTimeStatisticsRequest
{
    /// <summary>
    /// The SID of the Workspace with the resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// Only calculate real-time statistics on this TaskChannel. Can be the TaskChannel's SID or its <c>unique_name</c>, such as <c>voice</c>, <c>sms</c>, or <c>default</c>.
    /// </summary>
    public string? TaskChannel { get; init; }
}
