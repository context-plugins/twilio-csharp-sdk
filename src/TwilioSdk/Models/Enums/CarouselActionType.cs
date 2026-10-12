using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CarouselActionType>))]
public sealed record CarouselActionType : OpenStringEnum<CarouselActionType>
{
    private CarouselActionType(string value) : base(value)
    {
    }

    public static readonly CarouselActionType Url = new("URL");

    public static readonly CarouselActionType PhoneNumber = new("PHONE_NUMBER");

    public static readonly CarouselActionType QuickReply = new("QUICK_REPLY");

    public TResult Match<TResult>(Func<TResult> onUrl,
        Func<TResult> onPhoneNumber,
        Func<TResult> onQuickReply,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Url => onUrl(),
            _ when this == PhoneNumber => onPhoneNumber(),
            _ when this == QuickReply => onQuickReply(),
            _ => otherwise(Value)
        };

    public void Match(Action onUrl, Action onPhoneNumber, Action onQuickReply, Action<string> otherwise)
    {
        if (this == Url) onUrl();
        else if (this == PhoneNumber) onPhoneNumber();
        else if (this == QuickReply) onQuickReply();
        else otherwise(Value);
    }
}
