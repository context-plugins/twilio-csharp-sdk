using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ConversationsV1Webhook;

/// <summary>
/// The inputs of the DeleteConversationScopedWebhook operation.
/// </summary>
public sealed record DeleteConversationScopedWebhookRequest
{
    /// <summary>
    /// The unique ID of the <see href="https://www.twilio.com/docs/conversations/api/conversation-resource">Conversation</see> for this webhook.
    /// </summary>
    public required string ConversationSid { get; init; }

    /// <summary>
    /// A 34 character string that uniquely identifies this resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WH[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
