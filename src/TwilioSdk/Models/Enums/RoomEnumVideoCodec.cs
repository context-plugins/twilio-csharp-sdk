using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RoomEnumVideoCodec>))]
public sealed record RoomEnumVideoCodec : OpenStringEnum<RoomEnumVideoCodec>
{
    private RoomEnumVideoCodec(string value) : base(value)
    {
    }

    public static readonly RoomEnumVideoCodec Vp8 = new("VP8");

    public static readonly RoomEnumVideoCodec H264 = new("H264");

    public TResult Match<TResult>(Func<TResult> onVp8, Func<TResult> onH264, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Vp8 => onVp8(),
            _ when this == H264 => onH264(),
            _ => otherwise(Value)
        };

    public void Match(Action onVp8, Action onH264, Action<string> otherwise)
    {
        if (this == Vp8) onVp8();
        else if (this == H264) onH264();
        else otherwise(Value);
    }
}
