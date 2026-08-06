using System.Text.Json.Serialization;

namespace TwilioSdk.Models;

public record CreateNewPasskeysFactorRequest
{
    [JsonPropertyName("friendly_name")]
    public required string FriendlyName { get; init; }

    [JsonPropertyName("identity")]
    public required string Identity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("config")]
    public Config? Config { get; init; }
}
