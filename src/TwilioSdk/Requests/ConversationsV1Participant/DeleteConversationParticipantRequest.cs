using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.ConversationsV1Participant;

/// <summary>
/// The inputs of the DeleteConversationParticipant operation.
/// </summary>
public sealed record DeleteConversationParticipantRequest
{
    /// <summary>
    /// The unique ID of the <see href="https://www.twilio.com/docs/conversations/api/conversation-resource">Conversation</see> for this participant.
    /// </summary>
    public required string ConversationSid { get; init; }

    /// <summary>
    /// A 34 character string that uniquely identifies this resource.
    /// </summary>
    public required string Sid { get; init; }

    /// <summary>
    /// The X-Twilio-Webhook-Enabled HTTP request header
    /// </summary>
    public Confirmation? XTwilioWebhookEnabled { get; init; }
}
