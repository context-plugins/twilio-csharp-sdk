using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1WorkerReservation;

/// <summary>
/// The inputs of the FetchWorkerReservation operation.
/// </summary>
public sealed record FetchWorkerReservationRequest
{
    /// <summary>
    /// The SID of the Workspace with the WorkerReservation resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The SID of the reserved Worker resource with the WorkerReservation resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WK[0-9a-fA-F]{32}$")]
    public required string WorkerSid { get; init; }

    /// <summary>
    /// The SID of the WorkerReservation resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WR[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
