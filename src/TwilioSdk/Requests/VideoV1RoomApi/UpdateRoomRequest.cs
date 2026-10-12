using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.VideoV1RoomApi;

/// <summary>
/// The inputs of the UpdateRoom operation.
/// </summary>
public sealed record UpdateRoomRequest
{
    /// <summary>
    /// The SID of the Room resource to update.
    /// </summary>
    public required string Sid { get; init; }

    public required RecordingTranscriptionEnumStatus Status { get; init; }
}
