using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Channel5>))]
public sealed record Channel5 : OpenStringEnum<Channel5>
{
    private Channel5(string value) : base(value)
    {
    }

    public static readonly Channel5 Voice = new("VOICE");

    public static readonly Channel5 Sms = new("SMS");

    public static readonly Channel5 Rcs = new("RCS");

    public static readonly Channel5 Email = new("EMAIL");

    public static readonly Channel5 Whatsapp = new("WHATSAPP");

    public static readonly Channel5 Chat = new("CHAT");

    public static readonly Channel5 Api = new("API");

    public static readonly Channel5 System = new("SYSTEM");

    public TResult Match<TResult>(Func<TResult> onVoice,
        Func<TResult> onSms,
        Func<TResult> onRcs,
        Func<TResult> onEmail,
        Func<TResult> onWhatsapp,
        Func<TResult> onChat,
        Func<TResult> onApi,
        Func<TResult> onSystem,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Voice => onVoice(),
            _ when this == Sms => onSms(),
            _ when this == Rcs => onRcs(),
            _ when this == Email => onEmail(),
            _ when this == Whatsapp => onWhatsapp(),
            _ when this == Chat => onChat(),
            _ when this == Api => onApi(),
            _ when this == System => onSystem(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoice,
        Action onSms,
        Action onRcs,
        Action onEmail,
        Action onWhatsapp,
        Action onChat,
        Action onApi,
        Action onSystem,
        Action<string> otherwise)
    {
        if (this == Voice) onVoice();
        else if (this == Sms) onSms();
        else if (this == Rcs) onRcs();
        else if (this == Email) onEmail();
        else if (this == Whatsapp) onWhatsapp();
        else if (this == Chat) onChat();
        else if (this == Api) onApi();
        else if (this == System) onSystem();
        else otherwise(Value);
    }
}
