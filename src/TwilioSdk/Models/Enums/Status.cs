using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of the country for the sender Id
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed record Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Live = new("LIVE");

    public static readonly Status NotLive = new("NOT_LIVE");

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
