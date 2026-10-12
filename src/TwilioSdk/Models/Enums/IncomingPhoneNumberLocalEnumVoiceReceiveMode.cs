using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IncomingPhoneNumberLocalEnumVoiceReceiveMode>))]
public sealed record IncomingPhoneNumberLocalEnumVoiceReceiveMode : OpenStringEnum<IncomingPhoneNumberLocalEnumVoiceReceiveMode>
{
    private IncomingPhoneNumberLocalEnumVoiceReceiveMode(string value) : base(value)
    {
    }

    public static readonly IncomingPhoneNumberLocalEnumVoiceReceiveMode Voice = new("voice");

    public static readonly IncomingPhoneNumberLocalEnumVoiceReceiveMode Fax = new("fax");

    public TResult Match<TResult>(Func<TResult> onVoice, Func<TResult> onFax, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Voice => onVoice(),
            _ when this == Fax => onFax(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoice, Action onFax, Action<string> otherwise)
    {
        if (this == Voice) onVoice();
        else if (this == Fax) onFax();
        else otherwise(Value);
    }
}
