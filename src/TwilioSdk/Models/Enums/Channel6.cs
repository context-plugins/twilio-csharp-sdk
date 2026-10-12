using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Channel6>))]
public sealed record Channel6 : OpenStringEnum<Channel6>
{
    private Channel6(string value) : base(value)
    {
    }

    public static readonly Channel6 Voice = new("VOICE");

    public static readonly Channel6 Sms = new("SMS");

    public static readonly Channel6 Rcs = new("RCS");

    public static readonly Channel6 Whatsapp = new("WHATSAPP");

    public static readonly Channel6 Chat = new("CHAT");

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
