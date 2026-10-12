using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.InsightsV1Metric;

/// <summary>
/// The inputs of the ListMetric operation.
/// </summary>
public sealed record ListMetricRequest
{
    /// <summary>
    /// The unique SID identifier of the Call.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public required string CallSid { get; init; }

    /// <summary>
    /// The Edge of this Metric. One of <c>unknown_edge</c>, <c>carrier_edge</c>, <c>sip_edge</c>, <c>sdk_edge</c> or <c>client_edge</c>.
    /// </summary>
    public MetricEnumTwilioEdge? Edge { get; init; }

    /// <summary>
    /// The Direction of this Metric. One of <c>unknown</c>, <c>inbound</c>, <c>outbound</c> or <c>both</c>.
    /// </summary>
    public MetricEnumStreamDirection? Direction { get; init; }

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
