using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The container format of the media files used by the compositions created by the composition hook. If <c>mp4</c> or <c>webm</c>, <c>audio_sources</c> must have one or more tracks and/or a <c>video_layout</c> element must contain a valid <c>video_sources</c> list, otherwise an error occurs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CompositionHookEnumFormat>))]
public sealed record CompositionHookEnumFormat : OpenStringEnum<CompositionHookEnumFormat>
{
    private CompositionHookEnumFormat(string value) : base(value)
    {
    }

    public static readonly CompositionHookEnumFormat Mp4 = new("mp4");

    public static readonly CompositionHookEnumFormat Webm = new("webm");

    public TResult Match<TResult>(Func<TResult> onMp4, Func<TResult> onWebm, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Mp4 => onMp4(),
            _ when this == Webm => onWebm(),
            _ => otherwise(Value)
        };

    public void Match(Action onMp4, Action onWebm, Action<string> otherwise)
    {
        if (this == Mp4) onMp4();
        else if (this == Webm) onWebm();
        else otherwise(Value);
    }
}
