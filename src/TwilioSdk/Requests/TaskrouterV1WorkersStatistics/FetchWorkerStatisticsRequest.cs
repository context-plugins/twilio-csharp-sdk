using System;
using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1WorkersStatistics;

/// <summary>
/// The inputs of the FetchWorkerStatistics operation.
/// </summary>
public sealed record FetchWorkerStatisticsRequest
{
    /// <summary>
    /// The SID of the Workspace with the Worker to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// Only calculate statistics since this many minutes in the past. The default 15 minutes. This is helpful for displaying statistics for the last 15 minutes, 240 minutes (4 hours), and 480 minutes (8 hours) to see trends.
    /// </summary>
    public int? Minutes { get; init; }

    /// <summary>
    /// Only calculate statistics from this date and time and later, specified in <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> format.
    /// </summary>
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// Only calculate statistics from this date and time and earlier, specified in GMT as an <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> date-time.
    /// </summary>
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// The SID of the TaskQueue for which to fetch Worker statistics.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WQ[0-9a-fA-F]{32}$")]
    public string? TaskQueueSid { get; init; }

    /// <summary>
    /// The <c>friendly_name</c> of the TaskQueue for which to fetch Worker statistics.
    /// </summary>
    public string? TaskQueueName { get; init; }

    /// <summary>
    /// Only include Workers with <c>friendly_name</c> values that match this parameter.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// Only calculate statistics on this TaskChannel. Can be the TaskChannel's SID or its <c>unique_name</c>, such as <c>voice</c>, <c>sms</c>, or <c>default</c>.
    /// </summary>
    public string? TaskChannel { get; init; }
}
