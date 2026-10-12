namespace TwilioSdk.Requests.VideoV1PublishedTrack;

/// <summary>
/// The inputs of the FetchRoomParticipantPublishedTrack operation.
/// </summary>
public sealed record FetchRoomParticipantPublishedTrackRequest
{
    /// <summary>
    /// The SID of the Room resource where the Track resource to fetch is published.
    /// </summary>
    public required string RoomSid { get; init; }

    /// <summary>
    /// The SID of the Participant resource with the published track to fetch.
    /// </summary>
    public required string ParticipantSid { get; init; }

    /// <summary>
    /// The SID of the RoomParticipantPublishedTrack resource to fetch.
    /// </summary>
    public required string Sid { get; init; }
}
