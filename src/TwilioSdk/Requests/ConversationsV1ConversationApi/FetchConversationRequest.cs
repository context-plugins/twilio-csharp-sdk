namespace TwilioSdk.Requests.ConversationsV1ConversationApi;

/// <summary>
/// The inputs of the FetchConversation operation.
/// </summary>
public sealed record FetchConversationRequest
{
    /// <summary>
    /// A 34 character string that uniquely identifies this resource. Can also be the <c>unique_name</c> of the Conversation.
    /// </summary>
    public required string Sid { get; init; }
}
