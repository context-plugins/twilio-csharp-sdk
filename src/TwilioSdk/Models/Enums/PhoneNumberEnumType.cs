using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PhoneNumberEnumType>))]
public sealed record PhoneNumberEnumType : OpenStringEnum<PhoneNumberEnumType>
{
    private PhoneNumberEnumType(string value) : base(value)
    {
    }

    public static readonly PhoneNumberEnumType Landline = new("landline");

    public static readonly PhoneNumberEnumType Mobile = new("mobile");

    public static readonly PhoneNumberEnumType Voip = new("voip");

    public TResult Match<TResult>(Func<TResult> onLandline,
        Func<TResult> onMobile,
        Func<TResult> onVoip,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Landline => onLandline(),
            _ when this == Mobile => onMobile(),
            _ when this == Voip => onVoip(),
            _ => otherwise(Value)
        };

    public void Match(Action onLandline, Action onMobile, Action onVoip, Action<string> otherwise)
    {
        if (this == Landline) onLandline();
        else if (this == Mobile) onMobile();
        else if (this == Voip) onVoip();
        else otherwise(Value);
    }
}
