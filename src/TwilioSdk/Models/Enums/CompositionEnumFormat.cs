using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The container format of the composition's media files as specified in the POST request that created the Composition resource. See <see href="https://www.twilio.com/docs/video/api/compositions-resource#http-post-parameters">POST Parameters</see> for more information.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CompositionEnumFormat>))]
public sealed record CompositionEnumFormat : OpenStringEnum<CompositionEnumFormat>
{
    private CompositionEnumFormat(string value) : base(value)
    {
    }

    public static readonly CompositionEnumFormat Mp4 = new("mp4");

    public static readonly CompositionEnumFormat Webm = new("webm");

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
