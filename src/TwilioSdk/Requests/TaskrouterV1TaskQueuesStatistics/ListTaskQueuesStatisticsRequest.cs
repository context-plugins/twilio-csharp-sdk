using System;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.TaskrouterV1TaskQueuesStatistics;

/// <summary>
/// The inputs of the ListTaskQueuesStatistics operation.
/// </summary>
public sealed record ListTaskQueuesStatisticsRequest
{
    /// <summary>
    /// The SID of the Workspace with the TaskQueues to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// Only calculate statistics from this date and time and earlier, specified in GMT as an <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> date-time.
    /// </summary>
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// The <c>friendly_name</c> of the TaskQueue statistics to read.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// Only calculate statistics since this many minutes in the past. The default is 15 minutes.
    /// </summary>
    public int? Minutes { get; init; }

    /// <summary>
    /// Only calculate statistics from this date and time and later, specified in <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> format.
    /// </summary>
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// Only calculate statistics on this TaskChannel. Can be the TaskChannel's SID or its <c>unique_name</c>, such as <c>voice</c>, <c>sms</c>, or <c>default</c>.
    /// </summary>
    public string? TaskChannel { get; init; }

    /// <summary>
    /// A comma separated list of values that describes the thresholds, in seconds, to calculate statistics on. For each threshold specified, the number of Tasks canceled and reservations accepted above and below the specified thresholds in seconds are computed.
    /// </summary>
    public string? SplitByWaitTime { get; init; }

    /// <summary>
    /// How many resources to return in each list page. The default is 50, and the maximum is 1000.
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public long? PageSize { get; init; }

    /// <summary>
    /// The page index. This value is simply for client state.
    /// </summary>
    [Minimum(0)]
    public int? Page { get; init; }

    /// <summary>
    /// The page token. This is provided by the API.
    /// </summary>
    public string? PageToken { get; init; }
}
