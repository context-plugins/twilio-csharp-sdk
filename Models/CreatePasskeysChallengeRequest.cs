using System.Text.Json.Serialization;

namespace TwilioSdk.Models;

public record CreatePasskeysChallengeRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("identity")]
    public string? Identity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("factor_sid")]
    public string? FactorSid { get; init; }
}
