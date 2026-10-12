using System;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.VideoV1CompositionApi;

/// <summary>
/// The inputs of the ListComposition operation.
/// </summary>
public sealed record ListCompositionRequest
{
    /// <summary>
    /// Read only Composition resources with this status. Can be: <c>enqueued</c>, <c>processing</c>, <c>completed</c>, <c>deleted</c>, or <c>failed</c>.
    /// </summary>
    public CompositionEnumStatus? Status { get; init; }

    /// <summary>
    /// Read only Composition resources created on or after this <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> date-time with time zone.
    /// </summary>
    public DateTimeOffset? DateCreatedAfter { get; init; }

    /// <summary>
    /// Read only Composition resources created before this ISO 8601 date-time with time zone.
    /// </summary>
    public DateTimeOffset? DateCreatedBefore { get; init; }

    /// <summary>
    /// Read only Composition resources with this Room SID.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RM[0-9a-fA-F]{32}$")]
    public string? RoomSid { get; init; }

    /// <summary>
    /// How many resources to return in each list page.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public long PageSize { get; init; } = 50L;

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
