namespace TwilioSdk.Requests.VideoV1Anonymize;

/// <summary>
/// The inputs of the UpdateRoomParticipantAnonymize operation.
/// </summary>
public sealed record UpdateRoomParticipantAnonymizeRequest
{
    /// <summary>
    /// The SID of the room with the participant to update.
    /// </summary>
    public required string RoomSid { get; init; }

    /// <summary>
    /// The SID of the RoomParticipant resource to update.
    /// </summary>
    public required string Sid { get; init; }
}
