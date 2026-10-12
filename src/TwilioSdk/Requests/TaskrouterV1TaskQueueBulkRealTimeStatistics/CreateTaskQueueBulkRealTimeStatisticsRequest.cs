using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1TaskQueueBulkRealTimeStatistics;

/// <summary>
/// The inputs of the CreateTaskQueueBulkRealTimeStatistics operation.
/// </summary>
public sealed record CreateTaskQueueBulkRealTimeStatisticsRequest
{
    /// <summary>
    /// The unique SID identifier of the Workspace.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    public object? Body { get; init; }
}
