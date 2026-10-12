using TwilioSdk.Models;

namespace TwilioSdk.Requests.ConversationsV2ConversationApi;

/// <summary>
/// The inputs of the CreateConversationWithConfig operation.
/// </summary>
public sealed record CreateConversationWithConfigRequest
{
    public V2ConversationsRequest? Body { get; init; }
}
