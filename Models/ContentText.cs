using System.Text.Json.Serialization;
using Twilio.Models.Enums;

namespace Twilio.Models;

public record ContentText
{
    /// <summary>
    /// Content type discriminator.
    /// </summary>
    [JsonPropertyName("type")]
    public required Type1 Type { get; init; }

    /// <summary>
    /// Message text content.
    /// </summary>
    [JsonPropertyName("text")]
    public required string Text { get; init; }
}
