using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TwilioSdk.Models;

public record LocaleResponse
{
    /// <summary>
    /// List of supported languages for opt-out configurations
    /// </summary>
    [JsonPropertyName("languages")]
    public required IReadOnlyList<LanguageProperties> Languages { get; init; }
}
