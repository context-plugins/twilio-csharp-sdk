using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record LookupRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("phone_numbers")]
    public IReadOnlyList<LookupRequestWithCorId>? PhoneNumbers { get; init; }
}
