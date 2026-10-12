using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV1InsightsQuestionnairesQuestionApi;

/// <summary>
/// The inputs of the DeleteInsightsQuestionnairesQuestion operation.
/// </summary>
public sealed record DeleteInsightsQuestionnairesQuestionRequest
{
    /// <summary>
    /// The SID of the question
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^GE[0-9a-fA-F]{32}$")]
    public required string QuestionSid { get; init; }

    /// <summary>
    /// The Authorization HTTP request header
    /// </summary>
    public string? Authorization { get; init; }
}
