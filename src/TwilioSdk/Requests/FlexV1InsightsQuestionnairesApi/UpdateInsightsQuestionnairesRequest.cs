using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV1InsightsQuestionnairesApi;

/// <summary>
/// The inputs of the UpdateInsightsQuestionnaires operation.
/// </summary>
public sealed record UpdateInsightsQuestionnairesRequest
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

    /// <summary>
    /// The flag to enable or disable questionnaire
    /// </summary>
    public required bool Active { get; init; }

    /// <summary>
    /// The name of this questionnaire
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// The description of this questionnaire
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// The list of questions sids under a questionnaire
    /// </summary>
    public IReadOnlyList<string>? QuestionSids { get; init; }
}
