using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.TaskrouterV1TaskReservation;

/// <summary>
/// The inputs of the ListTaskReservation operation.
/// </summary>
public sealed record ListTaskReservationRequest
{
    /// <summary>
    /// The SID of the Workspace with the TaskReservation resources to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The SID of the reserved Task resource with the TaskReservation resources to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WT[0-9a-fA-F]{32}$")]
    public required string TaskSid { get; init; }

    /// <summary>
    /// Returns the list of reservations for a task with a specified ReservationStatus.  Can be: <c>pending</c>, <c>accepted</c>, <c>rejected</c>, or <c>timeout</c>.
    /// </summary>
    public TaskReservationEnumStatus? ReservationStatus { get; init; }

    /// <summary>
    /// The SID of the reserved Worker resource to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WK[0-9a-fA-F]{32}$")]
    public string? WorkerSid { get; init; }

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
