using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ConversationsV1DeliveryReceipt;

/// <summary>
/// The inputs of the FetchConversationMessageReceipt operation.
/// </summary>
public sealed record FetchConversationMessageReceiptRequest
{
    /// <summary>
    /// The unique ID of the <see href="https://www.twilio.com/docs/conversations/api/conversation-resource">Conversation</see> for this message.
    /// </summary>
    public required string ConversationSid { get; init; }

    /// <summary>
    /// The SID of the message within a <see href="https://www.twilio.com/docs/conversations/api/conversation-resource">Conversation</see> the delivery receipt belongs to.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IM[0-9a-fA-F]{32}$")]
    public required string MessageSid { get; init; }

    /// <summary>
    /// A 34 character string that uniquely identifies this resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^DY[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
