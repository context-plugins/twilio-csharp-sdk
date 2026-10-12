using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The HTTP method that we should use to request the <c>fallback_url</c>. Can be: <c>GET</c> or <c>POST</c> and the default is <c>POST</c>. If an <c>application_sid</c> parameter is present, this parameter is ignored.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FallbackMethod>))]
public sealed record FallbackMethod : OpenStringEnum<FallbackMethod>
{
    private FallbackMethod(string value) : base(value)
    {
    }

    public static readonly FallbackMethod Get = new("GET");

    public static readonly FallbackMethod Post = new("POST");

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
