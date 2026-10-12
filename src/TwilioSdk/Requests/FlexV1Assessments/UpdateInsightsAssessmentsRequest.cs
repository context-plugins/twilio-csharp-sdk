using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV1Assessments;

/// <summary>
/// The inputs of the UpdateInsightsAssessments operation.
/// </summary>
public sealed record UpdateInsightsAssessmentsRequest
{
    /// <summary>
    /// The SID of the assessment to be modified
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FM[0-9a-fA-F]{32}$")]
    public required string AssessmentSid { get; init; }

    /// <summary>
    /// The Authorization HTTP request header
    /// </summary>
    public string? Authorization { get; init; }

    /// <summary>
    /// The offset of the conversation
    /// </summary>
    public required double Offset { get; init; }

    /// <summary>
    /// The answer text selected by user
    /// </summary>
    public required string AnswerText { get; init; }

    /// <summary>
    /// The id of the answer selected by user
    /// </summary>
    public required string AnswerId { get; init; }
}
