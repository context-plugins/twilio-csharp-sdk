using System.Text.Json.Serialization;

namespace Twilio.Models;

public record JobThresholds
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public double? Error { get; init; }
}
