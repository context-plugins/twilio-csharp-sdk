using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1TaskQueueRealTimeStatistics;

/// <summary>
/// The inputs of the FetchTaskQueueRealTimeStatistics operation.
/// </summary>
public sealed record FetchTaskQueueRealTimeStatisticsRequest
{
    /// <summary>
    /// The SID of the Workspace with the TaskQueue to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The SID of the TaskQueue for which to fetch statistics.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WQ[0-9a-fA-F]{32}$")]
    public required string TaskQueueSid { get; init; }

    /// <summary>
    /// The TaskChannel for which to fetch statistics. Can be the TaskChannel's SID or its <c>unique_name</c>, such as <c>voice</c>, <c>sms</c>, or <c>default</c>.
    /// </summary>
    public string? TaskChannel { get; init; }
}
