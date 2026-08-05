using System.Collections.Generic;
using System.Text.Json.Serialization;
using Twilio.Models.Enums;

namespace Twilio.Models;

public record V2ConversationsParticipantsRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public Type5? Type { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("profileId")]
    public string? ProfileId { get; init; }

    [JsonPropertyName("addresses")]
    public required IReadOnlyList<Address1> Addresses { get; init; }
}
