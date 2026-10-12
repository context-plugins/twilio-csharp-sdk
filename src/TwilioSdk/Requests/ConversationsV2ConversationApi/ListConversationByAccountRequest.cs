using System.Collections.Generic;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.ConversationsV2ConversationApi;

/// <summary>
/// The inputs of the ListConversationByAccount operation.
/// </summary>
public sealed record ListConversationByAccountRequest
{
    /// <summary>
    /// Filters for specific statuses
    /// </summary>
    public IReadOnlyList<Status31>? Status { get; init; }

    /// <summary>
    /// The resource identifier (such as callSid or messageSid) to filter conversations.
    /// </summary>
    public string? ChannelId { get; init; }

    /// <summary>
    /// Maximum number of items to return in a single response
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public int PageSize { get; init; } = 50;

    /// <summary>
    /// A URL-safe, base64-encoded token representing the page of results to return
    /// </summary>
    public string? PageToken { get; init; }
}
