using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TwilioSdk.Models;

public record SenderIdResponsePage
{
    /// <summary>
    /// List of Sender IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("results")]
    public IReadOnlyList<SenderId>? Results { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public PaginationMeta? Meta { get; init; }
}
