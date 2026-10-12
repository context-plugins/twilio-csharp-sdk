using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ConversationsV1Message;

/// <summary>
/// The inputs of the FetchServiceConversationMessage operation.
/// </summary>
public sealed record FetchServiceConversationMessageRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> the Participant resource is associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }

    /// <summary>
    /// The unique ID of the <see href="https://www.twilio.com/docs/conversations/api/conversation-resource">Conversation</see> for this message.
    /// </summary>
    public required string ConversationSid { get; init; }

    /// <summary>
    /// A 34 character string that uniquely identifies this resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IM[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
