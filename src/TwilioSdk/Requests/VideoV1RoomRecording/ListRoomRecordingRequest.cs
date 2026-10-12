using System;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.VideoV1RoomRecording;

/// <summary>
/// The inputs of the ListRoomRecording operation.
/// </summary>
public sealed record ListRoomRecordingRequest
{
    /// <summary>
    /// The SID of the room with the RoomRecording resources to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RM[0-9a-fA-F]{32}$")]
    public required string RoomSid { get; init; }

    /// <summary>
    /// Read only the recordings with this status. Can be: <c>processing</c>, <c>completed</c>, or <c>deleted</c>.
    /// </summary>
    public RoomRecordingEnumStatus? Status { get; init; }

    /// <summary>
    /// Read only the recordings that have this <c>source_sid</c>.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^[a-zA-Z]{2}[0-9a-fA-F]{32}$")]
    public string? SourceSid { get; init; }

    /// <summary>
    /// Read only recordings that started on or after this <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> datetime with time zone.
    /// </summary>
    public DateTimeOffset? DateCreatedAfter { get; init; }

    /// <summary>
    /// Read only Recordings that started before this <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> datetime with time zone.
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
