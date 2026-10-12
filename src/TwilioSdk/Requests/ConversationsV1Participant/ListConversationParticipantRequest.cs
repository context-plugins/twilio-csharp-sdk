using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.ConversationsV1Participant;

/// <summary>
/// The inputs of the ListConversationParticipant operation.
/// </summary>
public sealed record ListConversationParticipantRequest
{
    /// <summary>
    /// The unique ID of the <see href="https://www.twilio.com/docs/conversations/api/conversation-resource">Conversation</see> for participants.
    /// </summary>
    public required string ConversationSid { get; init; }

    /// <summary>
    /// How many resources to return in each list page. The default is 50, and the maximum is 100.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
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
