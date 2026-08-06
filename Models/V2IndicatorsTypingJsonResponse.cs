using System.Text.Json.Serialization;

namespace TwilioSdk.Models;

public record V2IndicatorsTypingJsonResponse
{
    /// <summary>
    /// Indicates if the typing indicator was sent successfully.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("success")]
    public bool? Success { get; init; }
}
