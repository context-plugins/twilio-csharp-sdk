namespace TwilioSdk.Requests.VideoV1SubscribeRules;

/// <summary>
/// The inputs of the UpdateRoomParticipantSubscribeRule operation.
/// </summary>
public sealed record UpdateRoomParticipantSubscribeRuleRequest
{
    /// <summary>
    /// The SID of the Room resource where the subscribe rules to update apply.
    /// </summary>
    public required string RoomSid { get; init; }

    /// <summary>
    /// The SID of the Participant resource to update the Subscribe Rules.
    /// </summary>
    public required string ParticipantSid { get; init; }

    /// <summary>
    /// A JSON-encoded array of subscribe rules. See the <see href="https://www.twilio.com/docs/video/api/track-subscriptions#specifying-sr">Specifying Subscribe Rules</see> section for further information.
    /// </summary>
    public object? Rules { get; init; }
}
