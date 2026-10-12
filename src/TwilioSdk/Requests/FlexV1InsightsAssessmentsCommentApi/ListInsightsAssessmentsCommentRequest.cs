using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.FlexV1InsightsAssessmentsCommentApi;

/// <summary>
/// The inputs of the ListInsightsAssessmentsComment operation.
/// </summary>
public sealed record ListInsightsAssessmentsCommentRequest
{
    /// <summary>
    /// The id of the segment.
    /// </summary>
    public string? SegmentId { get; init; }

    /// <summary>
    /// The id of the agent.
    /// </summary>
    public string? AgentId { get; init; }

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

    /// <summary>
    /// The Authorization HTTP request header
    /// </summary>
    public string? Authorization { get; init; }
}
