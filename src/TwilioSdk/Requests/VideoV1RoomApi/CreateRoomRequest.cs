using System.Collections.Generic;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.VideoV1RoomApi;

/// <summary>
/// The inputs of the CreateRoom operation.
/// </summary>
public sealed record CreateRoomRequest
{
    /// <summary>
    /// Deprecated, now always considered to be true.
    /// </summary>
    public bool? EnableTurn { get; init; }

    /// <summary>
    /// Type of room. Use <c>group</c> for new implementations. <c>go</c>, <c>peer-to-peer</c>, and <c>group-small</c> are deprecated.
    /// </summary>
    public RoomEnumRoomType? Type { get; init; }

    /// <summary>
    /// An application-defined string that uniquely identifies the resource. It can be used as a <c>room_sid</c> in place of the resource's <c>sid</c> in the URL to address the resource, assuming it does not contain any <see href="https://tools.ietf.org/html/rfc3986#section-2.2">reserved characters</see> that would need to be URL encoded. This value is unique for <c>in-progress</c> rooms. SDK clients can use this name to connect to the room. REST API clients can use this name in place of the Room SID to interact with the room as long as the room is <c>in-progress</c>.
    /// </summary>
    public string? UniqueName { get; init; }

    /// <summary>
    /// The URL Twilio should call using the <c>status_callback_method</c> to send status information to your application on every room event. See <see href="https://www.twilio.com/docs/video/api/status-callbacks">Status Callbacks</see> for more info.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? StatusCallback { get; init; }

    /// <summary>
    /// The HTTP method Twilio should use to call <c>status_callback</c>. Can be <c>POST</c> or <c>GET</c>.
    /// </summary>
    public AmdStatusCallbackMethod? StatusCallbackMethod { get; init; }

    /// <summary>
    /// The maximum number of concurrent Participants allowed in the room. The maximum allowed value is 50.
    /// </summary>
    public int? MaxParticipants { get; init; }

    /// <summary>
    /// Whether to start recording when Participants connect.
    /// </summary>
    public bool? RecordParticipantsOnConnect { get; init; }

    /// <summary>
    /// Whether to start transcriptions when Participants connect. If TranscriptionsConfiguration is not provided, default settings will be used.
    /// </summary>
    public bool? TranscribeParticipantsOnConnect { get; init; }

    /// <summary>
    /// An array of the video codecs that are supported when publishing a track in the room.  Can be: <c>VP8</c> and <c>H264</c>.
    /// </summary>
    public IReadOnlyList<RoomEnumVideoCodec>? VideoCodecs { get; init; }

    /// <summary>
    /// The region for the Room's media server.  Can be one of the <see href="https://www.twilio.com/docs/video/ip-addresses#group-rooms-media-servers">available Media Regions</see>.
    /// </summary>
    public string? MediaRegion { get; init; }

    /// <summary>
    /// A collection of Recording Rules that describe how to include or exclude matching tracks for recording
    /// </summary>
    public object? RecordingRules { get; init; }

    /// <summary>
    /// A collection of properties that describe transcription behaviour. If TranscribeParticipantsOnConnect is set to true and TranscriptionsConfiguration is not provided, default settings will be used.
    /// </summary>
    public object? TranscriptionsConfiguration { get; init; }

    /// <summary>
    /// When set to true, indicates that the participants in the room will only publish audio. No video tracks will be allowed.
    /// </summary>
    public bool? AudioOnly { get; init; }

    /// <summary>
    /// The maximum number of seconds a Participant can be connected to the room. The maximum possible value is 86400 seconds (24 hours). The default is 14400 seconds (4 hours).
    /// </summary>
    public int? MaxParticipantDuration { get; init; }

    /// <summary>
    /// Configures how long (in minutes) a room will remain active after last participant leaves. Valid values range from 1 to 60 minutes (no fractions).
    /// </summary>
    public int? EmptyRoomTimeout { get; init; }

    /// <summary>
    /// Configures how long (in minutes) a room will remain active if no one joins. Valid values range from 1 to 60 minutes (no fractions).
    /// </summary>
    public int? UnusedRoomTimeout { get; init; }

    /// <summary>
    /// When set to true, indicated that this is the large room.
    /// </summary>
    public bool? LargeRoom { get; init; }
}
