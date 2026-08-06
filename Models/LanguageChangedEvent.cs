using System.Text.Json.Serialization;

namespace TwilioSdk.Models;

public record LanguageChangedEvent
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tts_language_code")]
    public string? TtsLanguageCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("transcription_language_code")]
    public string? TranscriptionLanguageCode { get; init; }
}
