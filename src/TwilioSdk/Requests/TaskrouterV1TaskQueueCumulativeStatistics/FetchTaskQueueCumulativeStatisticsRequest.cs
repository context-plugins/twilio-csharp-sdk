using System;
using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1TaskQueueCumulativeStatistics;

/// <summary>
/// The inputs of the FetchTaskQueueCumulativeStatistics operation.
/// </summary>
public sealed record FetchTaskQueueCumulativeStatisticsRequest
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
    /// Only calculate statistics from this date and time and earlier, specified in GMT as an <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> date-time.
    /// </summary>
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// Only calculate statistics since this many minutes in the past. The default is 15 minutes.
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

    /// <summary>
    /// A comma separated list of values that describes the thresholds, in seconds, to calculate statistics on. For each threshold specified, the number of Tasks canceled and reservations accepted above and below the specified thresholds in seconds are computed. TaskRouter will calculate statistics on up to 10,000 Tasks/Reservations for any given threshold.
    /// </summary>
    public string? SplitByWaitTime { get; init; }
}
