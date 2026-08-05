using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record NumbersV1A2PRegistrationDetailsList
{
    [JsonPropertyName("data")]
    public required IReadOnlyList<NumbersV1A2PRegistrationDetails> Data { get; init; }
}
