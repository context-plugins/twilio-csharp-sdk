using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ConversationsV1Participant;

/// <summary>
/// The inputs of the FetchServiceConversationParticipant operation.
/// </summary>
public sealed record FetchServiceConversationParticipantRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> the Participant resource is associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }

    /// <summary>
    /// The unique ID of the <see href="https://www.twilio.com/docs/conversations/api/conversation-resource">Conversation</see> for this participant.
    /// </summary>
    public required string ConversationSid { get; init; }

    /// <summary>
    /// A 34 character string that uniquely identifies this resource. Alternatively, you can pass a Participant's <c>identity</c> rather than the SID.
    /// </summary>
    public required string Sid { get; init; }
}
