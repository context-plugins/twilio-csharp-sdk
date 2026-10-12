namespace TwilioSdk.Requests.VideoV1Transcriptions;

/// <summary>
/// The inputs of the FetchRoomTranscriptions operation.
/// </summary>
public sealed record FetchRoomTranscriptionsRequest
{
    /// <summary>
    /// The SID of the room with the transcriptions resource to fetch.
    /// </summary>
    public required string RoomSid { get; init; }

    /// <summary>
    /// The Twilio type id of the transcriptions resource to fetch.
    /// </summary>
    public required string Ttid { get; init; }
}
