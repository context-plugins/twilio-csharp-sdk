using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The HTTP method we should use when calling the <c>recording_status_callback</c> URL. Can be: <c>GET</c> or <c>POST</c> and the default is <c>POST</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RecordingStatusCallbackMethod>))]
public sealed record RecordingStatusCallbackMethod : OpenStringEnum<RecordingStatusCallbackMethod>
{
    private RecordingStatusCallbackMethod(string value) : base(value)
    {
    }

    public static readonly RecordingStatusCallbackMethod Get = new("GET");

    public static readonly RecordingStatusCallbackMethod Post = new("POST");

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
