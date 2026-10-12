using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The Interaction Channel's type. Can be: <c>sms</c>, <c>email</c>, <c>chat</c>, <c>whatsapp</c>, <c>web</c>, <c>messenger</c>, or <c>gbm</c>.
///  <b>Note:</b> These can be different from the task channel type specified in the Routing attributes. Task channel type corresponds to channel capacity while this channel type is the actual media type
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InteractionChannelEnumType>))]
public sealed record InteractionChannelEnumType : OpenStringEnum<InteractionChannelEnumType>
{
    private InteractionChannelEnumType(string value) : base(value)
    {
    }

    public static readonly InteractionChannelEnumType Voice = new("voice");

    public static readonly InteractionChannelEnumType Sms = new("sms");

    public static readonly InteractionChannelEnumType Email = new("email");

    public static readonly InteractionChannelEnumType Web = new("web");

    public static readonly InteractionChannelEnumType Whatsapp = new("whatsapp");

    public static readonly InteractionChannelEnumType Chat = new("chat");

    public static readonly InteractionChannelEnumType Messenger = new("messenger");

    public static readonly InteractionChannelEnumType Gbm = new("gbm");

    public TResult Match<TResult>(Func<TResult> onVoice,
        Func<TResult> onSms,
        Func<TResult> onEmail,
        Func<TResult> onWeb,
        Func<TResult> onWhatsapp,
        Func<TResult> onChat,
        Func<TResult> onMessenger,
        Func<TResult> onGbm,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Voice => onVoice(),
            _ when this == Sms => onSms(),
            _ when this == Email => onEmail(),
            _ when this == Web => onWeb(),
            _ when this == Whatsapp => onWhatsapp(),
            _ when this == Chat => onChat(),
            _ when this == Messenger => onMessenger(),
            _ when this == Gbm => onGbm(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoice,
        Action onSms,
        Action onEmail,
        Action onWeb,
        Action onWhatsapp,
        Action onChat,
        Action onMessenger,
        Action onGbm,
        Action<string> otherwise)
    {
        if (this == Voice) onVoice();
        else if (this == Sms) onSms();
        else if (this == Email) onEmail();
        else if (this == Web) onWeb();
        else if (this == Whatsapp) onWhatsapp();
        else if (this == Chat) onChat();
        else if (this == Messenger) onMessenger();
        else if (this == Gbm) onGbm();
        else otherwise(Value);
    }
}
