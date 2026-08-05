using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record ListVideoRoomSummaryResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rooms")]
    public IReadOnlyList<InsightsV1VideoRoomSummary>? Rooms { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta? Meta { get; init; }
}
