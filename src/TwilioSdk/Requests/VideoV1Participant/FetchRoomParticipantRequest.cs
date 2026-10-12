namespace TwilioSdk.Requests.VideoV1Participant;

/// <summary>
/// The inputs of the FetchRoomParticipant operation.
/// </summary>
public sealed record FetchRoomParticipantRequest
{
    /// <summary>
    /// The SID of the room with the Participant resource to fetch.
    /// </summary>
    public required string RoomSid { get; init; }

    /// <summary>
    /// The SID of the RoomParticipant resource to fetch.
    /// </summary>
    public required string Sid { get; init; }
}
