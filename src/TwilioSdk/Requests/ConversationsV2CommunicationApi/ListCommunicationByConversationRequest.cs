using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.ConversationsV2CommunicationApi;

/// <summary>
/// The inputs of the ListCommunicationByConversation operation.
/// </summary>
public sealed record ListCommunicationByConversationRequest
{
    public required string ConversationSid { get; init; }

    /// <summary>
    /// Resource identifier to filter communications
    /// </summary>
    public string? ChannelId { get; init; }

    /// <summary>
    /// Maximum number of items to return
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public int PageSize { get; init; } = 50;

    /// <summary>
    /// Page token for pagination
    /// </summary>
    public string? PageToken { get; init; }
}
