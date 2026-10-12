namespace TwilioSdk.Requests.ConversationsV2ConversationApi;

/// <summary>
/// The inputs of the FetchConversation2 operation.
/// </summary>
public sealed record FetchConversation2Request
{
    public required string Sid { get; init; }
}
