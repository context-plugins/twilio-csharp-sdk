using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record OptOutDefaultKeywordMessageResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultKeywords")]
    public IReadOnlyList<DefaultKeyword>? DefaultKeywords { get; init; }
}
