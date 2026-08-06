using System.Text.Json.Serialization;

namespace TwilioSdk.Models;

public record NumbersV1EmbeddedSession
{
    /// <summary>
    /// Session ID for the compliance embeddable.
    /// </summary>
    [JsonPropertyName("sessionId")]
    public required string SessionId { get; init; }

    /// <summary>
    /// Ephemeral session token for the compliance embeddable.
    /// </summary>
    [JsonPropertyName("sessionToken")]
    public required string SessionToken { get; init; }
}
