using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.VideoV1RoomRecording;

/// <summary>
/// The inputs of the DeleteRoomRecording operation.
/// </summary>
public sealed record DeleteRoomRecordingRequest
{
    /// <summary>
    /// The SID of the room with the RoomRecording resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RM[0-9a-fA-F]{32}$")]
    public required string RoomSid { get; init; }

    /// <summary>
    /// The SID of the RoomRecording resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RT[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
