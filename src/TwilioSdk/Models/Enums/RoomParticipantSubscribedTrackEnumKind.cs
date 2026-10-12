using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The track type. Can be: <c>audio</c>, <c>video</c> or <c>data</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoomParticipantSubscribedTrackEnumKind>))]
public sealed record RoomParticipantSubscribedTrackEnumKind : OpenStringEnum<RoomParticipantSubscribedTrackEnumKind>
{
    private RoomParticipantSubscribedTrackEnumKind(string value) : base(value)
    {
    }

    public static readonly RoomParticipantSubscribedTrackEnumKind Audio = new("audio");

    public static readonly RoomParticipantSubscribedTrackEnumKind Video = new("video");

    public static readonly RoomParticipantSubscribedTrackEnumKind Data = new("data");

    public TResult Match<TResult>(Func<TResult> onAudio,
        Func<TResult> onVideo,
        Func<TResult> onData,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Audio => onAudio(),
            _ when this == Video => onVideo(),
            _ when this == Data => onData(),
            _ => otherwise(Value)
        };

    public void Match(Action onAudio, Action onVideo, Action onData, Action<string> otherwise)
    {
        if (this == Audio) onAudio();
        else if (this == Video) onVideo();
        else if (this == Data) onData();
        else otherwise(Value);
    }
}
