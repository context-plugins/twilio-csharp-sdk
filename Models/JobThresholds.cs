using System.Text.Json.Serialization;

namespace TwilioSdk.Models;

public record JobThresholds
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public double? Error { get; init; }
}
