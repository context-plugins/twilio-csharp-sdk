using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The HTTP method we use to call <c>deauthorize_callback_url</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeauthorizeCallbackMethod>))]
public sealed record DeauthorizeCallbackMethod : OpenStringEnum<DeauthorizeCallbackMethod>
{
    private DeauthorizeCallbackMethod(string value) : base(value)
    {
    }

    public static readonly DeauthorizeCallbackMethod Get = new("GET");

    public static readonly DeauthorizeCallbackMethod Post = new("POST");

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
