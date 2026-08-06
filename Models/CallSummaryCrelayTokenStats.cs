using System.Text.Json.Serialization;

namespace TwilioSdk.Models;

public record CallSummaryCrelayTokenStats
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total")]
    public int? Total { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokens_per_second")]
    public CallSummaryCrelayRateStats? TokensPerSecond { get; init; }
}
