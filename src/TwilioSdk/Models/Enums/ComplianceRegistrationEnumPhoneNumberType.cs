using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The type of phone number of the Bundle's ownership request.  Can be <c>local</c>, <c>mobile</c>, <c>national</c>, or <c>toll-free</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComplianceRegistrationEnumPhoneNumberType>))]
public sealed record ComplianceRegistrationEnumPhoneNumberType : OpenStringEnum<ComplianceRegistrationEnumPhoneNumberType>
{
    private ComplianceRegistrationEnumPhoneNumberType(string value) : base(value)
    {
    }

    public static readonly ComplianceRegistrationEnumPhoneNumberType Local = new("local");

    public static readonly ComplianceRegistrationEnumPhoneNumberType National = new("national");

    public static readonly ComplianceRegistrationEnumPhoneNumberType Mobile = new("mobile");

    public static readonly ComplianceRegistrationEnumPhoneNumberType TollFree = new("toll-free");

    public TResult Match<TResult>(Func<TResult> onLocal,
        Func<TResult> onNational,
        Func<TResult> onMobile,
        Func<TResult> onTollFree,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Local => onLocal(),
            _ when this == National => onNational(),
            _ when this == Mobile => onMobile(),
            _ when this == TollFree => onTollFree(),
            _ => otherwise(Value)
        };

    public void Match(Action onLocal, Action onNational, Action onMobile, Action onTollFree, Action<string> otherwise)
    {
        if (this == Local) onLocal();
        else if (this == National) onNational();
        else if (this == Mobile) onMobile();
        else if (this == TollFree) onTollFree();
        else otherwise(Value);
    }
}
