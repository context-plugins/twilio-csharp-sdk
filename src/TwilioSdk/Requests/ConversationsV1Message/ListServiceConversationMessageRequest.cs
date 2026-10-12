using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.ConversationsV1Message;

/// <summary>
/// The inputs of the ListServiceConversationMessage operation.
/// </summary>
public sealed record ListServiceConversationMessageRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> the Participant resource is associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }

    /// <summary>
    /// The unique ID of the <see href="https://www.twilio.com/docs/conversations/api/conversation-resource">Conversation</see> for messages.
    /// </summary>
    public required string ConversationSid { get; init; }

    /// <summary>
    /// The sort order of the returned messages. Can be: <c>asc</c> (ascending) or <c>desc</c> (descending), with <c>asc</c> as the default.
    /// </summary>
    public ChallengeEnumListOrders? Order { get; init; }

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
