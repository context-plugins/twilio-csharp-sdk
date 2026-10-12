namespace TwilioSdk.Requests.InsightsV1Room;

/// <summary>
/// The inputs of the FetchVideoRoomSummary operation.
/// </summary>
public sealed record FetchVideoRoomSummaryRequest
{
    /// <summary>
    /// The SID of the Room resource.
    /// </summary>
    public required string RoomSid { get; init; }
}
