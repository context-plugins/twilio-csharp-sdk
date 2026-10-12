using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV1Assessments;

/// <summary>
/// The inputs of the CreateInsightsAssessments operation.
/// </summary>
public sealed record CreateInsightsAssessmentsRequest
{
    /// <summary>
    /// The Authorization HTTP request header
    /// </summary>
    public string? Authorization { get; init; }

    /// <summary>
    /// The SID of the category
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FY[0-9a-fA-F]{32}$")]
    public required string CategorySid { get; init; }

    /// <summary>
    /// The name of the category
    /// </summary>
    public required string CategoryName { get; init; }

    /// <summary>
    /// Segment Id of the conversation
    /// </summary>
    public required string SegmentId { get; init; }

    /// <summary>
    /// The id of the Agent
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// The offset of the conversation.
    /// </summary>
    public required double Offset { get; init; }

    /// <summary>
    /// The question SID selected for assessment
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^GE[0-9a-fA-F]{32}$")]
    public required string MetricId { get; init; }

    /// <summary>
    /// The question name of the assessment
    /// </summary>
    public required string MetricName { get; init; }

    /// <summary>
    /// The answer text selected by user
    /// </summary>
    public required string AnswerText { get; init; }

    /// <summary>
    /// The id of the answer selected by user
    /// </summary>
    public required string AnswerId { get; init; }

    /// <summary>
    /// Questionnaire SID of the associated question
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^GM[0-9a-fA-F]{32}$")]
    public required string QuestionnaireSid { get; init; }
}
