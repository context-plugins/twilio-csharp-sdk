using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The Mode of the Session. Can be: <c>message-only</c>, <c>voice-only</c>, or <c>voice-and-message</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SessionEnumMode>))]
public sealed record SessionEnumMode : OpenStringEnum<SessionEnumMode>
{
    private SessionEnumMode(string value) : base(value)
    {
    }

    public static readonly SessionEnumMode MessageOnly = new("message-only");

    public static readonly SessionEnumMode VoiceOnly = new("voice-only");

    public static readonly SessionEnumMode VoiceAndMessage = new("voice-and-message");

    public TResult Match<TResult>(Func<TResult> onMessageOnly,
        Func<TResult> onVoiceOnly,
        Func<TResult> onVoiceAndMessage,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MessageOnly => onMessageOnly(),
            _ when this == VoiceOnly => onVoiceOnly(),
            _ when this == VoiceAndMessage => onVoiceAndMessage(),
            _ => otherwise(Value)
        };

    public void Match(Action onMessageOnly, Action onVoiceOnly, Action onVoiceAndMessage, Action<string> otherwise)
    {
        if (this == MessageOnly) onMessageOnly();
        else if (this == VoiceOnly) onVoiceOnly();
        else if (this == VoiceAndMessage) onVoiceAndMessage();
        else otherwise(Value);
    }
}
