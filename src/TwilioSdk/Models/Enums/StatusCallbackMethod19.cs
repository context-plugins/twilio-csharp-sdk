using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The HTTP method Twilio uses when sending <c>status_callback</c> requests. Possible values are <c>GET</c> and <c>POST</c>. Default is <c>POST</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCallbackMethod19>))]
public sealed record StatusCallbackMethod19 : OpenStringEnum<StatusCallbackMethod19>
{
    private StatusCallbackMethod19(string value) : base(value)
    {
    }

    public static readonly StatusCallbackMethod19 Get = new("GET");

    public static readonly StatusCallbackMethod19 Post = new("POST");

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
