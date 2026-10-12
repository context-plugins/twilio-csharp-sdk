using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.ConversationsV1DeliveryReceipt;

/// <summary>
/// The inputs of the ListServiceConversationMessageReceipt operation.
/// </summary>
public sealed record ListServiceConversationMessageReceiptRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> the Message resource is associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }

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
    /// How many resources to return in each list page. The default is 50, and the maximum is 50.
    /// </summary>
    [Minimum(1)]
    [Maximum(50)]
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
