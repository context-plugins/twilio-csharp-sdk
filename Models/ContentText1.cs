using System.Text.Json.Serialization;
using Twilio.Models.Enums;

namespace Twilio.Models;

public record ContentText1
{
    [JsonPropertyName("type")]
    public required Type10 Type { get; init; }

    [JsonPropertyName("text")]
    public required string Text { get; init; }
}
