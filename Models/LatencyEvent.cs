using System.Text.Json.Serialization;

namespace TwilioSdk.Models;

public record LatencyEvent
{
    /// <summary>
    /// Latency in milliseconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("latency_ms")]
    public int? LatencyMs { get; init; }
}
