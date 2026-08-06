using System.Text.Json.Serialization;

namespace TwilioSdk.Models;

public record ContentText1
{
    [JsonPropertyName("type")]
    public string Type { get; } = "TEXT";

    [JsonPropertyName("text")]
    public required string Text { get; init; }
}
