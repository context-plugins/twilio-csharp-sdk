namespace TwilioSdk.Requests.VideoV1SubscribeRules;

/// <summary>
/// The inputs of the FetchRoomParticipantSubscribeRule operation.
/// </summary>
public sealed record FetchRoomParticipantSubscribeRuleRequest
{
    /// <summary>
    /// The SID of the Room resource where the subscribe rules to fetch apply.
    /// </summary>
    public required string RoomSid { get; init; }

    /// <summary>
    /// The SID of the Participant resource with the subscribe rules to fetch.
    /// </summary>
    public required string ParticipantSid { get; init; }
}
