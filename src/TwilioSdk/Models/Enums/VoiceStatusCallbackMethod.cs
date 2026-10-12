using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The HTTP method we use to call <c>voice_status_callback_url</c>. Either <c>GET</c> or <c>POST</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VoiceStatusCallbackMethod>))]
public sealed record VoiceStatusCallbackMethod : OpenStringEnum<VoiceStatusCallbackMethod>
{
    private VoiceStatusCallbackMethod(string value) : base(value)
    {
    }

    public static readonly VoiceStatusCallbackMethod Get = new("GET");

    public static readonly VoiceStatusCallbackMethod Post = new("POST");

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
