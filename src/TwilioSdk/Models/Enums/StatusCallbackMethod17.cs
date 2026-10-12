using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The http method for the status_callback (one of GET, POST).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCallbackMethod17>))]
public sealed record StatusCallbackMethod17 : OpenStringEnum<StatusCallbackMethod17>
{
    private StatusCallbackMethod17(string value) : base(value)
    {
    }

    public static readonly StatusCallbackMethod17 Get = new("GET");

    public static readonly StatusCallbackMethod17 Post = new("POST");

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
