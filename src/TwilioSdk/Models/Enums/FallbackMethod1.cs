using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The HTTP method for the fallback webhook.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FallbackMethod1>))]
public sealed record FallbackMethod1 : OpenStringEnum<FallbackMethod1>
{
    private FallbackMethod1(string value) : base(value)
    {
    }

    public static readonly FallbackMethod1 Post = new("POST");

    public static readonly FallbackMethod1 Put = new("PUT");

    public TResult Match<TResult>(Func<TResult> onPost, Func<TResult> onPut, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Post => onPost(),
            _ when this == Put => onPut(),
            _ => otherwise(Value)
        };

    public void Match(Action onPost, Action onPut, Action<string> otherwise)
    {
        if (this == Post) onPost();
        else if (this == Put) onPut();
        else otherwise(Value);
    }
}
