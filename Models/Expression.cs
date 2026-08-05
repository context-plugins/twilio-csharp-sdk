using System.Collections.Generic;
using System.Text.Json.Serialization;
using Twilio.Models.Enums;

namespace Twilio.Models;

public record Expression
{
    [JsonPropertyName("op")]
    public required Op Op { get; init; }

    [JsonPropertyName("field")]
    public required string Field { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("values")]
    public IReadOnlyList<string>? Values { get; init; }
}
