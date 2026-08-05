using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record RateLimitListResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rate_limits")]
    public IReadOnlyList<RateLimitResponse>? RateLimits { get; init; }
}
