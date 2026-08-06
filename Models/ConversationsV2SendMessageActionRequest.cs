using System.Text.Json.Serialization;

namespace TwilioSdk.Models;

public record ConversationsV2SendMessageActionRequest
{
    /// <summary>
    /// Action type discriminator. Accepted values: SEND_MESSAGE.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    [JsonPropertyName("payload")]
    public required ConversationsV2SendMessagePayload Payload { get; init; }
}
