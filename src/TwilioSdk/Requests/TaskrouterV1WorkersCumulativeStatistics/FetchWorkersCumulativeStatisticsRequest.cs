using System;
using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1WorkersCumulativeStatistics;

/// <summary>
/// The inputs of the FetchWorkersCumulativeStatistics operation.
/// </summary>
public sealed record FetchWorkersCumulativeStatisticsRequest
{
    /// <summary>
    /// The SID of the Workspace with the resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// Only calculate statistics from this date and time and earlier, specified in <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> format.
    /// </summary>
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// Only calculate statistics since this many minutes in the past. The default 15 minutes. This is helpful for displaying statistics for the last 15 minutes, 240 minutes (4 hours), and 480 minutes (8 hours) to see trends.
    /// </summary>
    public int? Minutes { get; init; }

    /// <summary>
    /// Only calculate statistics from this date and time and later, specified in <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> format.
    /// </summary>
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// Only calculate cumulative statistics on this TaskChannel. Can be the TaskChannel's SID or its <c>unique_name</c>, such as <c>voice</c>, <c>sms</c>, or <c>default</c>.
    /// </summary>
    public string? TaskChannel { get; init; }
}
