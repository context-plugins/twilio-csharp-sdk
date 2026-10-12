namespace TwilioSdk.Requests.ConversationsV1Participant;

/// <summary>
/// The inputs of the FetchConversationParticipant operation.
/// </summary>
public sealed record FetchConversationParticipantRequest
{
    /// <summary>
    /// The unique ID of the <see href="https://www.twilio.com/docs/conversations/api/conversation-resource">Conversation</see> for this participant.
    /// </summary>
    public required string ConversationSid { get; init; }

    /// <summary>
    /// A 34 character string that uniquely identifies this resource. Alternatively, you can pass a Participant's <c>identity</c> rather than the SID.
    /// </summary>
    public required string Sid { get; init; }
}
