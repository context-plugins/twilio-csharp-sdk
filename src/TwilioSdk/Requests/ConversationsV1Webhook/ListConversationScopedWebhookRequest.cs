using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.ConversationsV1Webhook;

/// <summary>
/// The inputs of the ListConversationScopedWebhook operation.
/// </summary>
public sealed record ListConversationScopedWebhookRequest
{
    /// <summary>
    /// The unique ID of the <see href="https://www.twilio.com/docs/conversations/api/conversation-resource">Conversation</see> for this webhook.
    /// </summary>
    public required string ConversationSid { get; init; }

    /// <summary>
    /// How many resources to return in each list page. The default is 5, and the maximum is 5.
    /// </summary>
    [Minimum(1)]
    [Maximum(5)]
    public long? PageSize { get; init; }

    /// <summary>
    /// The page index. This value is simply for client state.
    /// </summary>
    [Minimum(0)]
    public int? Page { get; init; }

    /// <summary>
    /// The page token. This is provided by the API.
    /// </summary>
    public string? PageToken { get; init; }
}
