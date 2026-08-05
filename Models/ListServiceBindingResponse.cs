using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record ListServiceBindingResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bindings")]
    public IReadOnlyList<ConversationsV1ServiceServiceBinding>? Bindings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta? Meta { get; init; }
}
