using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IncomingPhoneNumberTollFreeEnumVoiceReceiveMode>))]
public sealed record IncomingPhoneNumberTollFreeEnumVoiceReceiveMode : OpenStringEnum<IncomingPhoneNumberTollFreeEnumVoiceReceiveMode>
{
    private IncomingPhoneNumberTollFreeEnumVoiceReceiveMode(string value) : base(value)
    {
    }

    public static readonly IncomingPhoneNumberTollFreeEnumVoiceReceiveMode Voice = new("voice");

    public static readonly IncomingPhoneNumberTollFreeEnumVoiceReceiveMode Fax = new("fax");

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
