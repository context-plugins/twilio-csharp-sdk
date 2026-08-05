using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record ListExecutionResponse1
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executions")]
    public IReadOnlyList<StudioV2FlowExecution>? Executions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta? Meta { get; init; }
}
