using TwilioSdk.Models;

namespace TwilioSdk.Requests.ConversationsV2ParticipantApi;

/// <summary>
/// The inputs of the UpdateParticipantInConversation operation.
/// </summary>
public sealed record UpdateParticipantInConversationRequest
{
    public required string ConversationSid { get; init; }

    public required string Sid { get; init; }

    public V2ConversationsParticipantsRequest1? Body { get; init; }
}
