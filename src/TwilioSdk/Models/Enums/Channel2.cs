using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Channel type for sending communications. Note: VOICE is receive-only and not supported for send operations.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Channel2>))]
public sealed record Channel2 : OpenStringEnum<Channel2>
{
    private Channel2(string value) : base(value)
    {
    }

    public static readonly Channel2 Sms = new("SMS");

    public static readonly Channel2 Rcs = new("RCS");

    public static readonly Channel2 Whatsapp = new("WHATSAPP");

    public static readonly Channel2 Chat = new("CHAT");

    public TResult Match<TResult>(Func<TResult> onSms,
        Func<TResult> onRcs,
        Func<TResult> onWhatsapp,
        Func<TResult> onChat,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sms => onSms(),
            _ when this == Rcs => onRcs(),
            _ when this == Whatsapp => onWhatsapp(),
            _ when this == Chat => onChat(),
            _ => otherwise(Value)
        };

    public void Match(Action onSms, Action onRcs, Action onWhatsapp, Action onChat, Action<string> otherwise)
    {
        if (this == Sms) onSms();
        else if (this == Rcs) onRcs();
        else if (this == Whatsapp) onWhatsapp();
        else if (this == Chat) onChat();
        else otherwise(Value);
    }
}
