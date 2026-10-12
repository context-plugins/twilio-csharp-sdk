using TwilioSdk.Models;

namespace TwilioSdk.Requests.ConversationsV2CommunicationApi;

/// <summary>
/// The inputs of the CreateCommunicationInConversation operation.
/// </summary>
public sealed record CreateCommunicationInConversationRequest
{
    public required string ConversationSid { get; init; }

    public V2ConversationsCommunicationsRequest? Body { get; init; }
}
