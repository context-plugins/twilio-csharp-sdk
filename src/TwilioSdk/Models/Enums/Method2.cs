using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// How to pass the update request data. Can be <c>GET</c> or <c>POST</c> and the default is <c>POST</c>. <c>POST</c> sends the data as encoded form data and <c>GET</c> sends the data as query parameters.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Method2>))]
public sealed record Method2 : OpenStringEnum<Method2>
{
    private Method2(string value) : base(value)
    {
    }

    public static readonly Method2 Get = new("GET");

    public static readonly Method2 Post = new("POST");

    public TResult Match<TResult>(Func<TResult> onGet, Func<TResult> onPost, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Get => onGet(),
            _ when this == Post => onPost(),
            _ => otherwise(Value)
        };

    public void Match(Action onGet, Action onPost, Action<string> otherwise)
    {
        if (this == Get) onGet();
        else if (this == Post) onPost();
        else otherwise(Value);
    }
}
