using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The method used to verify ownership of the number to be hosted. Can be: <c>phone-call</c> or <c>phone-bill</c> and the default is <c>phone-call</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HostedNumberOrderEnumVerificationType>))]
public sealed record HostedNumberOrderEnumVerificationType : OpenStringEnum<HostedNumberOrderEnumVerificationType>
{
    private HostedNumberOrderEnumVerificationType(string value) : base(value)
    {
    }

    public static readonly HostedNumberOrderEnumVerificationType PhoneCall = new("phone-call");

    public static readonly HostedNumberOrderEnumVerificationType PhoneBill = new("phone-bill");

    public TResult Match<TResult>(Func<TResult> onPhoneCall,
        Func<TResult> onPhoneBill,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PhoneCall => onPhoneCall(),
            _ when this == PhoneBill => onPhoneBill(),
            _ => otherwise(Value)
        };

    public void Match(Action onPhoneCall, Action onPhoneBill, Action<string> otherwise)
    {
        if (this == PhoneCall) onPhoneCall();
        else if (this == PhoneBill) onPhoneBill();
        else otherwise(Value);
    }
}
