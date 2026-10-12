using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV1InsightsQuestionnairesApi;

/// <summary>
/// The inputs of the DeleteInsightsQuestionnaires operation.
/// </summary>
public sealed record DeleteInsightsQuestionnairesRequest
{
    /// <summary>
    /// The SID of the questionnaire
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^GM[0-9a-fA-F]{32}$")]
    public required string QuestionnaireSid { get; init; }

    /// <summary>
    /// The Authorization HTTP request header
    /// </summary>
    public string? Authorization { get; init; }
}
