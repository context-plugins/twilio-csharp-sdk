using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ConversationsV1UserApi;

/// <summary>
/// The inputs of the FetchServiceUser operation.
/// </summary>
public sealed record FetchServiceUserRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> to fetch the User resource from.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }

    /// <summary>
    /// The SID of the User resource to fetch. This value can be either the <c>sid</c> or the <c>identity</c> of the User resource to fetch.
    /// </summary>
    public required string Sid { get; init; }
}
