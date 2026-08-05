using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record ListFlowResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flows")]
    public IReadOnlyList<StudioV1Flow>? Flows { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta? Meta { get; init; }
}
