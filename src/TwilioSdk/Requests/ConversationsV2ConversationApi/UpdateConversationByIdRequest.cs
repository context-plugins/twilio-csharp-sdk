using TwilioSdk.Models;

namespace TwilioSdk.Requests.ConversationsV2ConversationApi;

/// <summary>
/// The inputs of the UpdateConversationById operation.
/// </summary>
public sealed record UpdateConversationByIdRequest
{
    public required string Sid { get; init; }

    /// <summary>
    /// The conversation to update
    /// </summary>
    public V2ConversationsRequest1? Body { get; init; }
}
