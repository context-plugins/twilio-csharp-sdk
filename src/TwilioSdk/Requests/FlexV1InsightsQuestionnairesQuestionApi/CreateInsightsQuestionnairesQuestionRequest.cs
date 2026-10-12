using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV1InsightsQuestionnairesQuestionApi;

/// <summary>
/// The inputs of the CreateInsightsQuestionnairesQuestion operation.
/// </summary>
public sealed record CreateInsightsQuestionnairesQuestionRequest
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
    /// The question.
    /// </summary>
    public required string Question { get; init; }

    /// <summary>
    /// The answer_set for the question.
    /// </summary>
    public required string AnswerSetId { get; init; }

    /// <summary>
    /// The flag to enable for disable NA for answer.
    /// </summary>
    public required bool AllowNa { get; init; }

    /// <summary>
    /// The description for the question.
    /// </summary>
    public string? Description { get; init; }
}
