using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record ListWorkspaceResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspaces")]
    public IReadOnlyList<TaskrouterV1Workspace>? Workspaces { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta? Meta { get; init; }
}
