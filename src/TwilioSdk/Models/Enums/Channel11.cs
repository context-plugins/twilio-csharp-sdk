using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Channel type for the Participant address.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Channel11>))]
public sealed record Channel11 : OpenStringEnum<Channel11>
{
    private Channel11(string value) : base(value)
    {
    }

    public static readonly Channel11 Voice = new("VOICE");

    public static readonly Channel11 Sms = new("SMS");

    public static readonly Channel11 Rcs = new("RCS");

    public static readonly Channel11 Whatsapp = new("WHATSAPP");

    public static readonly Channel11 Chat = new("CHAT");

    public TResult Match<TResult>(Func<TResult> onVoice,
        Func<TResult> onSms,
        Func<TResult> onRcs,
        Func<TResult> onWhatsapp,
        Func<TResult> onChat,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Voice => onVoice(),
            _ when this == Sms => onSms(),
            _ when this == Rcs => onRcs(),
            _ when this == Whatsapp => onWhatsapp(),
            _ when this == Chat => onChat(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoice,
        Action onSms,
        Action onRcs,
        Action onWhatsapp,
        Action onChat,
        Action<string> otherwise)
    {
        if (this == Voice) onVoice();
        else if (this == Sms) onSms();
        else if (this == Rcs) onRcs();
        else if (this == Whatsapp) onWhatsapp();
        else if (this == Chat) onChat();
        else otherwise(Value);
    }
}
