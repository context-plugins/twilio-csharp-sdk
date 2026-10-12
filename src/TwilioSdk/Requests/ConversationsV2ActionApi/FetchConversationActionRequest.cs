namespace TwilioSdk.Requests.ConversationsV2ActionApi;

/// <summary>
/// The inputs of the FetchConversationAction operation.
/// </summary>
public sealed record FetchConversationActionRequest
{
    public required string ConversationId { get; init; }

    public required string ActionId { get; init; }
}
