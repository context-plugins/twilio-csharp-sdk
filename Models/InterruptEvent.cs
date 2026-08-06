using System.Text.Json.Serialization;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Models;

public record InterruptEvent
{
    /// <summary>
    /// Type of interruption event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public Type4? Type { get; init; }
}
