using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.TaskrouterV1WorkerReservation;

/// <summary>
/// The inputs of the ListWorkerReservation operation.
/// </summary>
public sealed record ListWorkerReservationRequest
{
    /// <summary>
    /// The SID of the Workspace with the WorkerReservation resources to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The SID of the reserved Worker resource with the WorkerReservation resources to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WK[0-9a-fA-F]{32}$")]
    public required string WorkerSid { get; init; }

    /// <summary>
    /// Returns the list of reservations for a worker with a specified ReservationStatus. Can be: <c>pending</c>, <c>accepted</c>, <c>rejected</c>, <c>timeout</c>, <c>canceled</c>, or <c>rescinded</c>.
    /// </summary>
    public WorkerReservationEnumStatus? ReservationStatus { get; init; }

    /// <summary>
    /// How many resources to return in each list page. The default is 50, and the maximum is 1000.
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public long? PageSize { get; init; }

    /// <summary>
    /// The page index. This value is simply for client state.
    /// </summary>
    [Minimum(0)]
    public int? Page { get; init; }

    /// <summary>
    /// The page token. This is provided by the API.
    /// </summary>
    public string? PageToken { get; init; }
}
