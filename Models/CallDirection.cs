using System.Text.Json.Serialization;

namespace TwilioSdk.Models;

/// <summary>
/// Number of calls made in each direction.
/// </summary>
public record CallDirection
{
    /// <summary>
    /// Number of outbound calls
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outbound")]
    public int? Outbound { get; init; }

    /// <summary>
    /// Number of inbound calls
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inbound")]
    public int? Inbound { get; init; }
}
