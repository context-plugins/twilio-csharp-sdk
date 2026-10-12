namespace TwilioSdk.Requests.ConversationsV1UserConversation;

/// <summary>
/// The inputs of the DeleteUserConversation operation.
/// </summary>
public sealed record DeleteUserConversationRequest
{
    /// <summary>
    /// The unique SID identifier of the <see href="https://www.twilio.com/docs/conversations/api/user-resource">User resource</see>. This value can be either the <c>sid</c> or the <c>identity</c> of the User resource.
    /// </summary>
    public required string UserSid { get; init; }

    /// <summary>
    /// The unique SID identifier of the Conversation. This value can be either the <c>sid</c> or the <c>unique_name</c> of the <see href="https://www.twilio.com/docs/conversations/api/conversation-resource">Conversation resource</see>.
    /// </summary>
    public required string ConversationSid { get; init; }
}
