using System;
using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1WorkflowCumulativeStatistics;

/// <summary>
/// The inputs of the FetchWorkflowCumulativeStatistics operation.
/// </summary>
public sealed record FetchWorkflowCumulativeStatisticsRequest
{
    /// <summary>
    /// The SID of the Workspace with the resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// Returns the list of Tasks that are being controlled by the Workflow with the specified Sid value.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WW[0-9a-fA-F]{32}$")]
    public required string WorkflowSid { get; init; }

    /// <summary>
    /// Only include usage that occurred on or before this date, specified in GMT as an <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> date-time.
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

    /// <summary>
    /// A comma separated list of values that describes the thresholds, in seconds, to calculate statistics on. For each threshold specified, the number of Tasks canceled and reservations accepted above and below the specified thresholds in seconds are computed. For example, <c>5,30</c> would show splits of Tasks that were canceled or accepted before and after 5 seconds and before and after 30 seconds. This can be used to show short abandoned Tasks or Tasks that failed to meet an SLA. TaskRouter will calculate statistics on up to 10,000 Tasks for any given threshold.
    /// </summary>
    public string? SplitByWaitTime { get; init; }
}
