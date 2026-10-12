using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The type of the requested phone number. One of <c>LOCAL</c>, <c>UNKNOWN</c>, <c>MOBILE</c>, <c>TOLL-FREE</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PortingPortabilityEnumNumberType>))]
public sealed record PortingPortabilityEnumNumberType : OpenStringEnum<PortingPortabilityEnumNumberType>
{
    private PortingPortabilityEnumNumberType(string value) : base(value)
    {
    }

    public static readonly PortingPortabilityEnumNumberType Local = new("LOCAL");

    public static readonly PortingPortabilityEnumNumberType Unknown = new("UNKNOWN");

    public static readonly PortingPortabilityEnumNumberType Mobile = new("MOBILE");

    public static readonly PortingPortabilityEnumNumberType TollFree = new("TOLL-FREE");

    public TResult Match<TResult>(Func<TResult> onLocal,
        Func<TResult> onUnknown,
        Func<TResult> onMobile,
        Func<TResult> onTollFree,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Local => onLocal(),
            _ when this == Unknown => onUnknown(),
            _ when this == Mobile => onMobile(),
            _ when this == TollFree => onTollFree(),
            _ => otherwise(Value)
        };

    public void Match(Action onLocal, Action onUnknown, Action onMobile, Action onTollFree, Action<string> otherwise)
    {
        if (this == Local) onLocal();
        else if (this == Unknown) onUnknown();
        else if (this == Mobile) onMobile();
        else if (this == TollFree) onTollFree();
        else otherwise(Value);
    }
}
