using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CallToActionActionType>))]
public sealed record CallToActionActionType : OpenStringEnum<CallToActionActionType>
{
    private CallToActionActionType(string value) : base(value)
    {
    }

    public static readonly CallToActionActionType Url = new("URL");

    public static readonly CallToActionActionType PhoneNumber = new("PHONE_NUMBER");

    public static readonly CallToActionActionType CopyCode = new("COPY_CODE");

    public static readonly CallToActionActionType VoiceCall = new("VOICE_CALL");

    public static readonly CallToActionActionType VoiceCallRequest = new("VOICE_CALL_REQUEST");

    public TResult Match<TResult>(Func<TResult> onUrl,
        Func<TResult> onPhoneNumber,
        Func<TResult> onCopyCode,
        Func<TResult> onVoiceCall,
        Func<TResult> onVoiceCallRequest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Url => onUrl(),
            _ when this == PhoneNumber => onPhoneNumber(),
            _ when this == CopyCode => onCopyCode(),
            _ when this == VoiceCall => onVoiceCall(),
            _ when this == VoiceCallRequest => onVoiceCallRequest(),
            _ => otherwise(Value)
        };

    public void Match(Action onUrl,
        Action onPhoneNumber,
        Action onCopyCode,
        Action onVoiceCall,
        Action onVoiceCallRequest,
        Action<string> otherwise)
    {
        if (this == Url) onUrl();
        else if (this == PhoneNumber) onPhoneNumber();
        else if (this == CopyCode) onCopyCode();
        else if (this == VoiceCall) onVoiceCall();
        else if (this == VoiceCallRequest) onVoiceCallRequest();
        else otherwise(Value);
    }
}
