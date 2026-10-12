using System;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.VideoV1CompositionHookApi;

/// <summary>
/// The inputs of the ListCompositionHook operation.
/// </summary>
public sealed record ListCompositionHookRequest
{
    /// <summary>
    /// Read only CompositionHook resources with an <c>enabled</c> value that matches this parameter.
    /// </summary>
    public bool? Enabled { get; init; }

    /// <summary>
    /// Read only CompositionHook resources created on or after this <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> datetime with time zone.
    /// </summary>
    public DateTimeOffset? DateCreatedAfter { get; init; }

    /// <summary>
    /// Read only CompositionHook resources created before this <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> datetime with time zone.
    /// </summary>
    public DateTimeOffset? DateCreatedBefore { get; init; }

    /// <summary>
    /// Read only CompositionHook resources with friendly names that match this string. The match is not case sensitive and can include asterisk <c>*</c> characters as wildcard match.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// How many resources to return in each list page. The default is 50, and the maximum is 1000.
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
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
