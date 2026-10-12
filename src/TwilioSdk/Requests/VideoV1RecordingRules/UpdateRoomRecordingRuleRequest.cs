namespace TwilioSdk.Requests.VideoV1RecordingRules;

/// <summary>
/// The inputs of the UpdateRoomRecordingRule operation.
/// </summary>
public sealed record UpdateRoomRecordingRuleRequest
{
    /// <summary>
    /// The SID of the Room resource where the recording rules to update apply.
    /// </summary>
    public required string RoomSid { get; init; }

    /// <summary>
    /// A JSON-encoded array of recording rules.
    /// </summary>
    public object? Rules { get; init; }
}
