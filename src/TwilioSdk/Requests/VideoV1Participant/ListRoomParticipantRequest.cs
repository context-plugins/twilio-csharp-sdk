using System;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.VideoV1Participant;

/// <summary>
/// The inputs of the ListRoomParticipant operation.
/// </summary>
public sealed record ListRoomParticipantRequest
{
    /// <summary>
    /// The SID of the room with the Participant resources to read.
    /// </summary>
    public required string RoomSid { get; init; }

    /// <summary>
    /// Read only the participants with this status. Can be: <c>connected</c> or <c>disconnected</c>. For <c>in-progress</c> Rooms the default Status is <c>connected</c>, for <c>completed</c> Rooms only <c>disconnected</c> Participants are returned.
    /// </summary>
    public RoomParticipantEnumStatus? Status { get; init; }

    /// <summary>
    /// Read only the Participants with this <see href="https://www.twilio.com/docs/chat/rest/user-resource">User</see> <c>identity</c> value.
    /// </summary>
    public string? Identity { get; init; }

    /// <summary>
    /// Read only Participants that started after this date in <see href="https://en.wikipedia.org/wiki/ISO_8601#UTC">ISO 8601</see> format.
    /// </summary>
    public DateTimeOffset? DateCreatedAfter { get; init; }

    /// <summary>
    /// Read only Participants that started before this date in <see href="https://en.wikipedia.org/wiki/ISO_8601#UTC">ISO 8601</see> format.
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
