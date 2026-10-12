using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.VideoV1RecordingApi;

/// <summary>
/// The inputs of the ListRecording2 operation.
/// </summary>
public sealed record ListRecording2Request
{
    /// <summary>
    /// Read only the recordings that have this status. Can be: <c>processing</c>, <c>completed</c>, or <c>deleted</c>.
    /// </summary>
    public RecordingEnumStatus1? Status { get; init; }

    /// <summary>
    /// Read only the recordings that have this <c>source_sid</c>.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^[a-zA-Z]{2}[0-9a-fA-F]{32}$")]
    public string? SourceSid { get; init; }

    /// <summary>
    /// Read only recordings with this <c>grouping_sid</c>, which may include a <c>participant_sid</c> and/or a <c>room_sid</c>.
    /// </summary>
    public IReadOnlyList<string>? GroupingSid { get; init; }

    /// <summary>
    /// Read only recordings that started on or after this <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> date-time with time zone.
    /// </summary>
    public DateTimeOffset? DateCreatedAfter { get; init; }

    /// <summary>
    /// Read only recordings that started before this <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> date-time with time zone, given as <c>YYYY-MM-DDThh:mm:ss+|-hh:mm</c> or <c>YYYY-MM-DDThh:mm:ssZ</c>.
    /// </summary>
    public DateTimeOffset? DateCreatedBefore { get; init; }

    /// <summary>
    /// Read only recordings that have this media type. Can be either <c>audio</c> or <c>video</c>.
    /// </summary>
    public RecordingEnumType? MediaType { get; init; }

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
