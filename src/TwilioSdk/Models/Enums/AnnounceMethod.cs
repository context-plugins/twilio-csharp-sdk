using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The HTTP method used to call <c>announce_url</c>. Can be: <c>GET</c> or <c>POST</c> and the default is <c>POST</c>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AnnounceMethod>))]
public sealed record AnnounceMethod : OpenStringEnum<AnnounceMethod>
{
    private AnnounceMethod(string value) : base(value)
    {
    }

    public static readonly AnnounceMethod Get = new("GET");

    public static readonly AnnounceMethod Post = new("POST");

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
