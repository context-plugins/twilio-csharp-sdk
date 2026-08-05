using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record LookupResponse1
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("phone_numbers")]
    public IReadOnlyList<LookupBatchResponse>? PhoneNumbers { get; init; }
}
