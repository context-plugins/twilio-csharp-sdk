using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record ListShortCodeResponse1
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("short_codes")]
    public IReadOnlyList<MessagingV1ServiceShortCode>? ShortCodes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta? Meta { get; init; }
}
