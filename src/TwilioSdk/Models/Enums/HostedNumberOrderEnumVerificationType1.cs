using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The method used to verify ownership of the number to be hosted. Can be: <c>phone-call</c> or <c>phone-bill</c> and the default is <c>phone-call</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HostedNumberOrderEnumVerificationType1>))]
public sealed record HostedNumberOrderEnumVerificationType1 : OpenStringEnum<HostedNumberOrderEnumVerificationType1>
{
    private HostedNumberOrderEnumVerificationType1(string value) : base(value)
    {
    }

    public static readonly HostedNumberOrderEnumVerificationType1 PhoneCall = new("phone-call");

    public TResult Match<TResult>(Func<TResult> onPhoneCall, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PhoneCall => onPhoneCall(),
            _ => otherwise(Value)
        };

    public void Match(Action onPhoneCall, Action<string> otherwise)
    {
        if (this == PhoneCall) onPhoneCall();
        else otherwise(Value);
    }
}
