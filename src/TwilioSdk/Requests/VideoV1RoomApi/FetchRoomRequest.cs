namespace TwilioSdk.Requests.VideoV1RoomApi;

/// <summary>
/// The inputs of the FetchRoom operation.
/// </summary>
public sealed record FetchRoomRequest
{
    /// <summary>
    /// The SID of the Room resource to fetch.
    /// </summary>
    public required string Sid { get; init; }
}
