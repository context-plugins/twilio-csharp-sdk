namespace TwilioSdk.Requests.VideoV1Transcriptions;

/// <summary>
/// The inputs of the CreateRoomTranscriptions operation.
/// </summary>
public sealed record CreateRoomTranscriptionsRequest
{
    /// <summary>
    /// The SID of the room new transcriptions resource to be created.
    /// </summary>
    public required string RoomSid { get; init; }

    /// <summary>
    /// A collection of properties that describe transcription behaviour.
    /// </summary>
    public object? Configuration { get; init; }
}
