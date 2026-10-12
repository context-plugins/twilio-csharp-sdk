using TwilioSdk.Models;

namespace TwilioSdk.Requests.ConversationsV2ActionApi;

/// <summary>
/// The inputs of the CreateConversationAction operation.
/// </summary>
public sealed record CreateConversationActionRequest
{
    public required string ConversationId { get; init; }

    /// <summary>
    /// The action to perform.
    /// </summary>
    public required ConversationsV2SendMessageActionRequest Body { get; init; }
}
