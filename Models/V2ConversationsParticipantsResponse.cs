using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record V2ConversationsParticipantsResponse
{
    [JsonPropertyName("participants")]
    public required IReadOnlyList<ConversationsV2Participant> Participants { get; init; }

    [JsonPropertyName("meta")]
    public required Meta2 Meta { get; init; }
}
