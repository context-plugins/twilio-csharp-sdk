using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV1InsightsQuestionnairesCategoryApi;

/// <summary>
/// The inputs of the DeleteInsightsQuestionnairesCategory operation.
/// </summary>
public sealed record DeleteInsightsQuestionnairesCategoryRequest
{
    /// <summary>
    /// The SID of the category to be deleted
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FY[0-9a-fA-F]{32}$")]
    public required string CategorySid { get; init; }

    /// <summary>
    /// The Authorization HTTP request header
    /// </summary>
    public string? Authorization { get; init; }
}
