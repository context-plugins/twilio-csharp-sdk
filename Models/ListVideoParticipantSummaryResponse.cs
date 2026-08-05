using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record ListVideoParticipantSummaryResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("participants")]
    public IReadOnlyList<InsightsV1VideoRoomSummaryVideoParticipantSummary>? Participants { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta? Meta { get; init; }
}
