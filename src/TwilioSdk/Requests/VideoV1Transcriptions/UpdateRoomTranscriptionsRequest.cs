using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.VideoV1Transcriptions;

/// <summary>
/// The inputs of the UpdateRoomTranscriptions operation.
/// </summary>
public sealed record UpdateRoomTranscriptionsRequest
{
    /// <summary>
    /// The SID of the room with the transcriptions resource to update.
    /// </summary>
    public required string RoomSid { get; init; }

    /// <summary>
    /// The Twilio type id of the transcriptions resource to update.
    /// </summary>
    public required string Ttid { get; init; }

    /// <summary>
    /// The status of the transcriptions resource.
    /// </summary>
    public RoomTranscriptionsEnumStatus? Status { get; init; }

    /// <summary>
    /// A collection of properties that describe transcription behaviour.
    /// </summary>
    public object? Configuration { get; init; }
}
