using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record ListInteractionChannelParticipantResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("participants")]
    public IReadOnlyList<FlexV1InteractionInteractionChannelInteractionChannelParticipant>? Participants { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta? Meta { get; init; }
}
