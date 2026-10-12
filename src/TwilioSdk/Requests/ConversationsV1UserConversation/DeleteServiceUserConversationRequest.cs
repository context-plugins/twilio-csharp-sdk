using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ConversationsV1UserConversation;

/// <summary>
/// The inputs of the DeleteServiceUserConversation operation.
/// </summary>
public sealed record DeleteServiceUserConversationRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> the Conversation resource is associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }

    /// <summary>
    /// The unique SID identifier of the <see href="https://www.twilio.com/docs/conversations/api/user-resource">User resource</see>. This value can be either the <c>sid</c> or the <c>identity</c> of the User resource.
    /// </summary>
    public required string UserSid { get; init; }

    /// <summary>
    /// The unique SID identifier of the Conversation. This value can be either the <c>sid</c> or the <c>unique_name</c> of the <see href="https://www.twilio.com/docs/conversations/api/conversation-resource">Conversation resource</see>.
    /// </summary>
    public required string ConversationSid { get; init; }
}
