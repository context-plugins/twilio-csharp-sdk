using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Whether the phone number requires an <see href="https://www.twilio.com/docs/usage/api/address">Address</see> registered with Twilio. Can be: <c>none</c>, <c>any</c>, <c>local</c>, or <c>foreign</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IncomingPhoneNumberTollFreeEnumAddressRequirement>))]
public sealed record IncomingPhoneNumberTollFreeEnumAddressRequirement : OpenStringEnum<IncomingPhoneNumberTollFreeEnumAddressRequirement>
{
    private IncomingPhoneNumberTollFreeEnumAddressRequirement(string value) : base(value)
    {
    }

    public static readonly IncomingPhoneNumberTollFreeEnumAddressRequirement None = new("none");

    public static readonly IncomingPhoneNumberTollFreeEnumAddressRequirement Any = new("any");

    public static readonly IncomingPhoneNumberTollFreeEnumAddressRequirement Local = new("local");

    public static readonly IncomingPhoneNumberTollFreeEnumAddressRequirement Foreign = new("foreign");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onAny,
        Func<TResult> onLocal,
        Func<TResult> onForeign,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Any => onAny(),
            _ when this == Local => onLocal(),
            _ when this == Foreign => onForeign(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onAny, Action onLocal, Action onForeign, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Any) onAny();
        else if (this == Local) onLocal();
        else if (this == Foreign) onForeign();
        else otherwise(Value);
    }
}
