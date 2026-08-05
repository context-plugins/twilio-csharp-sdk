using System.Text.Json.Serialization;
using Twilio.Models.Enums;

namespace Twilio.Models;

public record ContentTranscription1
{
    [JsonPropertyName("type")]
    public required Type11 Type { get; init; }

    [JsonPropertyName("text")]
    public required string Text { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("transcription")]
    public Transcription1? Transcription { get; init; }
}
