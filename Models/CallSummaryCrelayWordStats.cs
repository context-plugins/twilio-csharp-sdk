using System.Text.Json.Serialization;

namespace TwilioSdk.Models;

public record CallSummaryCrelayWordStats
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total")]
    public int? Total { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("words_per_minute")]
    public CallSummaryCrelayRateStats? WordsPerMinute { get; init; }
}
