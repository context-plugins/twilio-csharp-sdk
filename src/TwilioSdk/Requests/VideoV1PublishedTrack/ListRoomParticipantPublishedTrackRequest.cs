using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.VideoV1PublishedTrack;

/// <summary>
/// The inputs of the ListRoomParticipantPublishedTrack operation.
/// </summary>
public sealed record ListRoomParticipantPublishedTrackRequest
{
    /// <summary>
    /// The SID of the Room resource where the Track resources to read are published.
    /// </summary>
    public required string RoomSid { get; init; }

    /// <summary>
    /// The SID of the Participant resource with the published tracks to read.
    /// </summary>
    public required string ParticipantSid { get; init; }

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
