using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Source via which the request came from. Can be Twilsock.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatsTwilsockRatelimitingerrorsEnumSource>))]
public sealed record StatsTwilsockRatelimitingerrorsEnumSource : OpenStringEnum<StatsTwilsockRatelimitingerrorsEnumSource>
{
    private StatsTwilsockRatelimitingerrorsEnumSource(string value) : base(value)
    {
    }

    public static readonly StatsTwilsockRatelimitingerrorsEnumSource Twilsock = new("TWILSOCK");

    public TResult Match<TResult>(Func<TResult> onTwilsock, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Twilsock => onTwilsock(),
            _ => otherwise(Value)
        };

    public void Match(Action onTwilsock, Action<string> otherwise)
    {
        if (this == Twilsock) onTwilsock();
        else otherwise(Value);
    }
}
