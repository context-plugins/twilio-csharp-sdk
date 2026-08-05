using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record ListInsightsAssessmentsCommentResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("comments")]
    public IReadOnlyList<FlexV1InsightsAssessmentsComment>? Comments { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta? Meta { get; init; }
}
