using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record ListInsightsQuestionnairesCategoryResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("categories")]
    public IReadOnlyList<FlexV1InsightsQuestionnairesCategory>? Categories { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta? Meta { get; init; }
}
