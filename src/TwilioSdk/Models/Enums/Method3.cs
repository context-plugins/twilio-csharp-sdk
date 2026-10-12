using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The HTTP method Twilio will use when requesting the above <c>Url</c>. Either <c>GET</c> or <c>POST</c>. Default is <c>POST</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Method3>))]
public sealed record Method3 : OpenStringEnum<Method3>
{
    private Method3(string value) : base(value)
    {
    }

    public static readonly Method3 Get = new("GET");

    public static readonly Method3 Post = new("POST");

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
