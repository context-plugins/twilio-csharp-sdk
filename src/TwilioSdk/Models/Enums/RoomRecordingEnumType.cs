using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The recording's media type. Can be: <c>audio</c> or <c>video</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoomRecordingEnumType>))]
public sealed record RoomRecordingEnumType : OpenStringEnum<RoomRecordingEnumType>
{
    private RoomRecordingEnumType(string value) : base(value)
    {
    }

    public static readonly RoomRecordingEnumType Audio = new("audio");

    public static readonly RoomRecordingEnumType Video = new("video");

    public static readonly RoomRecordingEnumType Data = new("data");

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
