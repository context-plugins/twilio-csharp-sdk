using TwilioSdk.Models;

namespace TwilioSdk.Requests.ConversationsV2ParticipantApi;

/// <summary>
/// The inputs of the CreateParticipantInConversation operation.
/// </summary>
public sealed record CreateParticipantInConversationRequest
{
    public required string ConversationSid { get; init; }

    public V2ConversationsParticipantsRequest? Body { get; init; }
}
