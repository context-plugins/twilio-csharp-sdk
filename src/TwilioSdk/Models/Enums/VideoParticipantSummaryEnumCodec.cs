using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<VideoParticipantSummaryEnumCodec>))]
public sealed record VideoParticipantSummaryEnumCodec : OpenStringEnum<VideoParticipantSummaryEnumCodec>
{
    private VideoParticipantSummaryEnumCodec(string value) : base(value)
    {
    }

    public static readonly VideoParticipantSummaryEnumCodec Vp8 = new("VP8");

    public static readonly VideoParticipantSummaryEnumCodec H264 = new("H264");

    public static readonly VideoParticipantSummaryEnumCodec Vp9 = new("VP9");

    public static readonly VideoParticipantSummaryEnumCodec Opus = new("opus");

    public TResult Match<TResult>(Func<TResult> onVp8,
        Func<TResult> onH264,
        Func<TResult> onVp9,
        Func<TResult> onOpus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Vp8 => onVp8(),
            _ when this == H264 => onH264(),
            _ when this == Vp9 => onVp9(),
            _ when this == Opus => onOpus(),
            _ => otherwise(Value)
        };

    public void Match(Action onVp8, Action onH264, Action onVp9, Action onOpus, Action<string> otherwise)
    {
        if (this == Vp8) onVp8();
        else if (this == H264) onH264();
        else if (this == Vp9) onVp9();
        else if (this == Opus) onOpus();
        else otherwise(Value);
    }
}
