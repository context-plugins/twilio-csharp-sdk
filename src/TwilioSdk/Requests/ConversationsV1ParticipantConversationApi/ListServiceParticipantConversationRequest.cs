using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.ConversationsV1ParticipantConversationApi;

/// <summary>
/// The inputs of the ListServiceParticipantConversation operation.
/// </summary>
public sealed record ListServiceParticipantConversationRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> the Participant Conversations resource is associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }

    /// <summary>
    /// A unique string identifier for the conversation participant as <see href="https://www.twilio.com/docs/conversations/api/user-resource">Conversation User</see>. This parameter is non-null if (and only if) the participant is using the Conversations SDK to communicate. Limited to 256 characters.
    /// </summary>
    public string? Identity { get; init; }

    /// <summary>
    /// A unique string identifier for the conversation participant who's not a Conversation User. This parameter could be found in messaging_binding.address field of Participant resource. It should be url-encoded.
    /// </summary>
    public string? Address { get; init; }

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
