using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.VideoV1Participant;

/// <summary>
/// The inputs of the UpdateRoomParticipant operation.
/// </summary>
public sealed record UpdateRoomParticipantRequest
{
    /// <summary>
    /// The SID of the room with the participant to update.
    /// </summary>
    public required string RoomSid { get; init; }

    /// <summary>
    /// The SID of the RoomParticipant resource to update.
    /// </summary>
    public required string Sid { get; init; }

    /// <summary>
    /// The status of the Participant. Can be: <c>connected</c> or <c>disconnected</c>.
    /// </summary>
    public RoomParticipantEnumStatus? Status { get; init; }
}
