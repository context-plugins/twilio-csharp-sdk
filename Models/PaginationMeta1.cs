using System.Text.Json.Serialization;

namespace Twilio.Models;

public record PaginationMeta1
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("previous_token")]
    public string? PreviousToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_token")]
    public string? NextToken { get; init; }
}
