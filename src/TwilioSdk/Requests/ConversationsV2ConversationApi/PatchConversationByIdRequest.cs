using TwilioSdk.Models;

namespace TwilioSdk.Requests.ConversationsV2ConversationApi;

/// <summary>
/// The inputs of the PatchConversationById operation.
/// </summary>
public sealed record PatchConversationByIdRequest
{
    public required string Sid { get; init; }

    /// <summary>
    /// The conversation fields to update
    /// </summary>
    public V2ConversationsRequest2? Body { get; init; }
}
