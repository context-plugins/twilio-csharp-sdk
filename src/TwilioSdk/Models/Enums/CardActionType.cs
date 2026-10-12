using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CardActionType>))]
public sealed record CardActionType : OpenStringEnum<CardActionType>
{
    private CardActionType(string value) : base(value)
    {
    }

    public static readonly CardActionType Url = new("URL");

    public static readonly CardActionType PhoneNumber = new("PHONE_NUMBER");

    public static readonly CardActionType QuickReply = new("QUICK_REPLY");

    public static readonly CardActionType CopyCode = new("COPY_CODE");

    public static readonly CardActionType VoiceCall = new("VOICE_CALL");

    public TResult Match<TResult>(Func<TResult> onUrl,
        Func<TResult> onPhoneNumber,
        Func<TResult> onQuickReply,
        Func<TResult> onCopyCode,
        Func<TResult> onVoiceCall,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Url => onUrl(),
            _ when this == PhoneNumber => onPhoneNumber(),
            _ when this == QuickReply => onQuickReply(),
            _ when this == CopyCode => onCopyCode(),
            _ when this == VoiceCall => onVoiceCall(),
            _ => otherwise(Value)
        };

    public void Match(Action onUrl,
        Action onPhoneNumber,
        Action onQuickReply,
        Action onCopyCode,
        Action onVoiceCall,
        Action<string> otherwise)
    {
        if (this == Url) onUrl();
        else if (this == PhoneNumber) onPhoneNumber();
        else if (this == QuickReply) onQuickReply();
        else if (this == CopyCode) onCopyCode();
        else if (this == VoiceCall) onVoiceCall();
        else otherwise(Value);
    }
}
