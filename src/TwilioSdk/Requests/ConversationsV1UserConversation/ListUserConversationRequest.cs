using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.ConversationsV1UserConversation;

/// <summary>
/// The inputs of the ListUserConversation operation.
/// </summary>
public sealed record ListUserConversationRequest
{
    /// <summary>
    /// The unique SID identifier of the <see href="https://www.twilio.com/docs/conversations/api/user-resource">User resource</see>. This value can be either the <c>sid</c> or the <c>identity</c> of the User resource.
    /// </summary>
    public required string UserSid { get; init; }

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
