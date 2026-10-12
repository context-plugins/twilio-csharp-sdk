using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.ConversationsV1ConversationApi;

/// <summary>
/// The inputs of the DeleteServiceConversation operation.
/// </summary>
public sealed record DeleteServiceConversationRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> the Conversation resource is associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }

    /// <summary>
    /// A 34 character string that uniquely identifies this resource. Can also be the <c>unique_name</c> of the Conversation.
    /// </summary>
    public required string Sid { get; init; }

    /// <summary>
    /// The X-Twilio-Webhook-Enabled HTTP request header
    /// </summary>
    public Confirmation? XTwilioWebhookEnabled { get; init; }
}
