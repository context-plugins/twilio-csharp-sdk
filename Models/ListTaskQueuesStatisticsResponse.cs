using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record ListTaskQueuesStatisticsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("task_queues_statistics")]
    public IReadOnlyList<TaskrouterV1WorkspaceTaskQueueTaskQueuesStatistics>? TaskQueuesStatistics { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta? Meta { get; init; }
}
