using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RecordingEnumFormat>))]
public sealed record RecordingEnumFormat : OpenStringEnum<RecordingEnumFormat>
{
    private RecordingEnumFormat(string value) : base(value)
    {
    }

    public static readonly RecordingEnumFormat Mka = new("mka");

    public static readonly RecordingEnumFormat Mkv = new("mkv");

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
