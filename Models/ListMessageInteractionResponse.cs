using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record ListMessageInteractionResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("interactions")]
    public IReadOnlyList<ProxyV1ServiceSessionParticipantMessageInteraction>? Interactions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta? Meta { get; init; }
}
