namespace TwilioSdk.Requests.ConversationsV2ParticipantApi;

/// <summary>
/// The inputs of the FetchParticipant2 operation.
/// </summary>
public sealed record FetchParticipant2Request
{
    public required string ConversationSid { get; init; }

    public required string Sid { get; init; }
}
