using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Type of Address, value can be <c>whatsapp</c> or <c>sms</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConfigurationAddressEnumType>))]
public sealed record ConfigurationAddressEnumType : OpenStringEnum<ConfigurationAddressEnumType>
{
    private ConfigurationAddressEnumType(string value) : base(value)
    {
    }

    public static readonly ConfigurationAddressEnumType Sms = new("sms");

    public static readonly ConfigurationAddressEnumType Whatsapp = new("whatsapp");

    public static readonly ConfigurationAddressEnumType Messenger = new("messenger");

    public static readonly ConfigurationAddressEnumType Gbm = new("gbm");

    public static readonly ConfigurationAddressEnumType Email = new("email");

    public static readonly ConfigurationAddressEnumType Rcs = new("rcs");

    public static readonly ConfigurationAddressEnumType Apple = new("apple");

    public static readonly ConfigurationAddressEnumType Chat = new("chat");

    public TResult Match<TResult>(Func<TResult> onSms,
        Func<TResult> onWhatsapp,
        Func<TResult> onMessenger,
        Func<TResult> onGbm,
        Func<TResult> onEmail,
        Func<TResult> onRcs,
        Func<TResult> onApple,
        Func<TResult> onChat,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sms => onSms(),
            _ when this == Whatsapp => onWhatsapp(),
            _ when this == Messenger => onMessenger(),
            _ when this == Gbm => onGbm(),
            _ when this == Email => onEmail(),
            _ when this == Rcs => onRcs(),
            _ when this == Apple => onApple(),
            _ when this == Chat => onChat(),
            _ => otherwise(Value)
        };

    public void Match(Action onSms,
        Action onWhatsapp,
        Action onMessenger,
        Action onGbm,
        Action onEmail,
        Action onRcs,
        Action onApple,
        Action onChat,
        Action<string> otherwise)
    {
        if (this == Sms) onSms();
        else if (this == Whatsapp) onWhatsapp();
        else if (this == Messenger) onMessenger();
        else if (this == Gbm) onGbm();
        else if (this == Email) onEmail();
        else if (this == Rcs) onRcs();
        else if (this == Apple) onApple();
        else if (this == Chat) onChat();
        else otherwise(Value);
    }
}
