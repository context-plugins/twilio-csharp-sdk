using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Channel type. Required when participantId has multiple addresses or when using explicit address.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Channel4>))]
public sealed record Channel4 : OpenStringEnum<Channel4>
{
    private Channel4(string value) : base(value)
    {
    }

    public static readonly Channel4 Sms = new("SMS");

    public static readonly Channel4 Rcs = new("RCS");

    public static readonly Channel4 Whatsapp = new("WHATSAPP");

    public static readonly Channel4 Chat = new("CHAT");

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
