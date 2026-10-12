using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The HTTP method we should use when we call <c>recording_status_callback</c>. Can be: <c>GET</c> or <c>POST</c> and defaults to <c>POST</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RecordingStatusCallbackMethod2>))]
public sealed record RecordingStatusCallbackMethod2 : OpenStringEnum<RecordingStatusCallbackMethod2>
{
    private RecordingStatusCallbackMethod2(string value) : base(value)
    {
    }

    public static readonly RecordingStatusCallbackMethod2 Get = new("GET");

    public static readonly RecordingStatusCallbackMethod2 Post = new("POST");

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
