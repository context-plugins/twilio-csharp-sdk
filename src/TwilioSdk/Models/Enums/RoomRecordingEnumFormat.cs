using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RoomRecordingEnumFormat>))]
public sealed record RoomRecordingEnumFormat : OpenStringEnum<RoomRecordingEnumFormat>
{
    private RoomRecordingEnumFormat(string value) : base(value)
    {
    }

    public static readonly RoomRecordingEnumFormat Mka = new("mka");

    public static readonly RoomRecordingEnumFormat Mkv = new("mkv");

    public TResult Match<TResult>(Func<TResult> onMka, Func<TResult> onMkv, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Mka => onMka(),
            _ when this == Mkv => onMkv(),
            _ => otherwise(Value)
        };

    public void Match(Action onMka, Action onMkv, Action<string> otherwise)
    {
        if (this == Mka) onMka();
        else if (this == Mkv) onMkv();
        else otherwise(Value);
    }
}
