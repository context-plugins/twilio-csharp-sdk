namespace TwilioSdk.Requests.InsightsV1Participant;

/// <summary>
/// The inputs of the FetchVideoParticipantSummary operation.
/// </summary>
public sealed record FetchVideoParticipantSummaryRequest
{
    /// <summary>
    /// The SID of the Room resource.
    /// </summary>
    public required string RoomSid { get; init; }

    /// <summary>
    /// The SID of the Participant resource.
    /// </summary>
    public required string ParticipantSid { get; init; }
}
