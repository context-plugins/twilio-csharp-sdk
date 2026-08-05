using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record ListContentAndApprovalsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contents")]
    public IReadOnlyList<ContentV1ContentAndApprovals>? Contents { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta? Meta { get; init; }
}
