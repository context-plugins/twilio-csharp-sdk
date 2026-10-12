namespace TwilioSdk.Requests.VideoV1RecordingRules;

/// <summary>
/// The inputs of the FetchRoomRecordingRule operation.
/// </summary>
public sealed record FetchRoomRecordingRuleRequest
{
    /// <summary>
    /// The SID of the Room resource where the recording rules to fetch apply.
    /// </summary>
    public required string RoomSid { get; init; }
}
