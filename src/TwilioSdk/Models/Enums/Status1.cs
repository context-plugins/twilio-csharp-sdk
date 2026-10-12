using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status1>))]
public sealed record Status1 : OpenStringEnum<Status1>
{
    private Status1(string value) : base(value)
    {
    }

    public static readonly Status1 Live = new("LIVE");

    public static readonly Status1 NotLive = new("NOT_LIVE");

    public TResult Match<TResult>(Func<TResult> onLive, Func<TResult> onNotLive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Live => onLive(),
            _ when this == NotLive => onNotLive(),
            _ => otherwise(Value)
        };

    public void Match(Action onLive, Action onNotLive, Action<string> otherwise)
    {
        if (this == Live) onLive();
        else if (this == NotLive) onNotLive();
        else otherwise(Value);
    }
}
