using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record ListActivityResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activities")]
    public IReadOnlyList<TaskrouterV1WorkspaceActivity>? Activities { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta? Meta { get; init; }
}
