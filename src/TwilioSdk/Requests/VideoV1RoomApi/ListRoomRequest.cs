using System;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.VideoV1RoomApi;

/// <summary>
/// The inputs of the ListRoom operation.
/// </summary>
public sealed record ListRoomRequest
{
    /// <summary>
    /// Read only the rooms with this status. Can be: <c>in-progress</c> (default) or <c>completed</c>
    /// </summary>
    public RecordingTranscriptionEnumStatus? Status { get; init; }

    /// <summary>
    /// Read only rooms with the this <c>unique_name</c>.
    /// </summary>
    public string? UniqueName { get; init; }

    /// <summary>
    /// Read only rooms that started on or after this date, given as <c>YYYY-MM-DD</c>.
    /// </summary>
    public DateTimeOffset? DateCreatedAfter { get; init; }

    /// <summary>
    /// Read only rooms that started before this date, given as <c>YYYY-MM-DD</c>.
    /// </summary>
    public DateTimeOffset? DateCreatedBefore { get; init; }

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
