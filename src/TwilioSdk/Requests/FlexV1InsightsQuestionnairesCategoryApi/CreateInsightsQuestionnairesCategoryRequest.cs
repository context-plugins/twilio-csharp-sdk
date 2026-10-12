namespace TwilioSdk.Requests.FlexV1InsightsQuestionnairesCategoryApi;

/// <summary>
/// The inputs of the CreateInsightsQuestionnairesCategory operation.
/// </summary>
public sealed record CreateInsightsQuestionnairesCategoryRequest
{
    /// <summary>
    /// The Authorization HTTP request header
    /// </summary>
    public string? Authorization { get; init; }

    /// <summary>
    /// The name of this category.
    /// </summary>
    public required string Name { get; init; }
}
