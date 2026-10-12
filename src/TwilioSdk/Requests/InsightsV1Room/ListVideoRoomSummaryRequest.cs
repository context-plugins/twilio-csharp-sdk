using System;
using System.Collections.Generic;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.InsightsV1Room;

/// <summary>
/// The inputs of the ListVideoRoomSummary operation.
/// </summary>
public sealed record ListVideoRoomSummaryRequest
{
    /// <summary>
    /// Type of room. Can be <c>go</c>, <c>peer_to_peer</c>, <c>group</c>, or <c>group_small</c>.
    /// </summary>
    public IReadOnlyList<VideoRoomSummaryEnumRoomType>? RoomType { get; init; }

    /// <summary>
    /// Codecs used by participants in the room. Can be <c>VP8</c>, <c>H264</c>, or <c>VP9</c>.
    /// </summary>
    public IReadOnlyList<VideoRoomSummaryEnumCodec>? Codec { get; init; }

    /// <summary>
    /// Room friendly name.
    /// </summary>
    public string? RoomName { get; init; }

    /// <summary>
    /// Only read rooms that started on or after this ISO 8601 timestamp.
    /// </summary>
    public DateTimeOffset? CreatedAfter { get; init; }

    /// <summary>
    /// Only read rooms that started before this ISO 8601 timestamp.
    /// </summary>
    public DateTimeOffset? CreatedBefore { get; init; }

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
