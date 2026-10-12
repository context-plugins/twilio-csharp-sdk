using System;
using System.Collections.Generic;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.ContentV2ContentAndApprovals;

/// <summary>
/// The inputs of the ListContentAndApprovals2 operation.
/// </summary>
public sealed record ListContentAndApprovals2Request
{
    /// <summary>
    /// How many resources to return in each list page. The default is 50, and the maximum is 1000.
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public int? PageSize { get; init; }

    /// <summary>
    /// The page index. This value is simply for client state.
    /// </summary>
    [Minimum(0)]
    public int? Page { get; init; }

    /// <summary>
    /// The page token. This is provided by the API.
    /// </summary>
    public string? PageToken { get; init; }

    /// <summary>
    /// Whether to sort by ascending or descending date updated
    /// </summary>
    public string? SortByDate { get; init; }

    /// <summary>
    /// Whether to sort by ascending or descending content name
    /// </summary>
    public string? SortByContentName { get; init; }

    /// <summary>
    /// Filter by &gt;=[date-time]
    /// </summary>
    public DateTimeOffset? DateCreatedAfter { get; init; }

    /// <summary>
    /// Filter by &lt;=[date-time]
    /// </summary>
    public DateTimeOffset? DateCreatedBefore { get; init; }

    /// <summary>
    /// Filter by Regex Pattern in content name
    /// </summary>
    public string? ContentName { get; init; }

    /// <summary>
    /// Filter by Regex Pattern in template content
    /// </summary>
    public string? Content { get; init; }

    /// <summary>
    /// Filter by array of valid language(s)
    /// </summary>
    public IReadOnlyList<string>? Language { get; init; }

    /// <summary>
    /// Filter by array of contentType(s)
    /// </summary>
    public IReadOnlyList<string>? ContentType { get; init; }

    /// <summary>
    /// Filter by array of ChannelEligibility(s), where ChannelEligibility=&lt;channel&gt;:&lt;status&gt;
    /// </summary>
    public IReadOnlyList<string>? ChannelEligibility { get; init; }
}
