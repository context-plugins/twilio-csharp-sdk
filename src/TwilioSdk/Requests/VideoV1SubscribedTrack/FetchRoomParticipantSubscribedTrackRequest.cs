using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.VideoV1SubscribedTrack;

/// <summary>
/// The inputs of the FetchRoomParticipantSubscribedTrack operation.
/// </summary>
public sealed record FetchRoomParticipantSubscribedTrackRequest
{
    /// <summary>
    /// The SID of the Room where the Track resource to fetch is subscribed.
    /// </summary>
    public required string RoomSid { get; init; }

    /// <summary>
    /// The SID of the participant that subscribes to the Track resource to fetch.
    /// </summary>
    public required string ParticipantSid { get; init; }

    /// <summary>
    /// The SID of the RoomParticipantSubscribedTrack resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MT[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
