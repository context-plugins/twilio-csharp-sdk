using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1TaskReservation;

/// <summary>
/// The inputs of the FetchTaskReservation operation.
/// </summary>
public sealed record FetchTaskReservationRequest
{
    /// <summary>
    /// The SID of the Workspace with the TaskReservation resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The SID of the reserved Task resource with the TaskReservation resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WT[0-9a-fA-F]{32}$")]
    public required string TaskSid { get; init; }

    /// <summary>
    /// The SID of the TaskReservation resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WR[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
