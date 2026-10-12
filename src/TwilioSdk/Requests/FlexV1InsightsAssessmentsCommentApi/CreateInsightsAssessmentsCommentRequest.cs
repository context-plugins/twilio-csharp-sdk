namespace TwilioSdk.Requests.FlexV1InsightsAssessmentsCommentApi;

/// <summary>
/// The inputs of the CreateInsightsAssessmentsComment operation.
/// </summary>
public sealed record CreateInsightsAssessmentsCommentRequest
{
    /// <summary>
    /// The Authorization HTTP request header
    /// </summary>
    public string? Authorization { get; init; }

    /// <summary>
    /// The ID of the category
    /// </summary>
    public required string CategoryId { get; init; }

    /// <summary>
    /// The name of the category
    /// </summary>
    public required string CategoryName { get; init; }

    /// <summary>
    /// The Assessment comment.
    /// </summary>
    public required string Comment { get; init; }

    /// <summary>
    /// The id of the segment.
    /// </summary>
    public required string SegmentId { get; init; }

    /// <summary>
    /// The id of the agent.
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// The offset
    /// </summary>
    public required double Offset { get; init; }
}
