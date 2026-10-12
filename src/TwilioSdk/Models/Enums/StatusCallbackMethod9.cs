using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The HTTP method we should use when requesting the <c>status_callback</c> URL. Can be: <c>GET</c> or <c>POST</c> and the default is <c>POST</c>. If an <c>application_sid</c> parameter is present, this parameter is ignored.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCallbackMethod9>))]
public sealed record StatusCallbackMethod9 : OpenStringEnum<StatusCallbackMethod9>
{
    private StatusCallbackMethod9(string value) : base(value)
    {
    }

    public static readonly StatusCallbackMethod9 Get = new("GET");

    public static readonly StatusCallbackMethod9 Post = new("POST");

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
