using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The codec used to encode the track. Can be: <c>VP8</c>, <c>H264</c>, <c>OPUS</c>, and <c>PCMU</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RecordingEnumCodec>))]
public sealed record RecordingEnumCodec : OpenStringEnum<RecordingEnumCodec>
{
    private RecordingEnumCodec(string value) : base(value)
    {
    }

    public static readonly RecordingEnumCodec Vp8 = new("VP8");

    public static readonly RecordingEnumCodec H264 = new("H264");

    public static readonly RecordingEnumCodec Opus = new("OPUS");

    public static readonly RecordingEnumCodec Pcmu = new("PCMU");

    public TResult Match<TResult>(Func<TResult> onVp8,
        Func<TResult> onH264,
        Func<TResult> onOpus,
        Func<TResult> onPcmu,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Vp8 => onVp8(),
            _ when this == H264 => onH264(),
            _ when this == Opus => onOpus(),
            _ when this == Pcmu => onPcmu(),
            _ => otherwise(Value)
        };

    public void Match(Action onVp8, Action onH264, Action onOpus, Action onPcmu, Action<string> otherwise)
    {
        if (this == Vp8) onVp8();
        else if (this == H264) onH264();
        else if (this == Opus) onOpus();
        else if (this == Pcmu) onPcmu();
        else otherwise(Value);
    }
}
