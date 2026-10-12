using System.Collections.Generic;

namespace TwilioSdk.Requests.FlexV1InsightsQuestionnairesApi;

/// <summary>
/// The inputs of the CreateInsightsQuestionnaires operation.
/// </summary>
public sealed record CreateInsightsQuestionnairesRequest
{
    /// <summary>
    /// The Authorization HTTP request header
    /// </summary>
    public string? Authorization { get; init; }

    /// <summary>
    /// The name of this questionnaire
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The description of this questionnaire
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// The flag to enable or disable questionnaire
    /// </summary>
    public bool? Active { get; init; }

    /// <summary>
    /// The list of questions sids under a questionnaire
    /// </summary>
    public IReadOnlyList<string>? QuestionSids { get; init; }
}
