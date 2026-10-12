using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<VerificationAttemptsSummaryEnumChannels>))]
public sealed record VerificationAttemptsSummaryEnumChannels : OpenStringEnum<VerificationAttemptsSummaryEnumChannels>
{
    private VerificationAttemptsSummaryEnumChannels(string value) : base(value)
    {
    }

    public static readonly VerificationAttemptsSummaryEnumChannels Sms = new("sms");

    public static readonly VerificationAttemptsSummaryEnumChannels Call = new("call");

    public static readonly VerificationAttemptsSummaryEnumChannels Email = new("email");

    public static readonly VerificationAttemptsSummaryEnumChannels Whatsapp = new("whatsapp");

    public static readonly VerificationAttemptsSummaryEnumChannels Rbm = new("rbm");

    public TResult Match<TResult>(Func<TResult> onSms,
        Func<TResult> onCall,
        Func<TResult> onEmail,
        Func<TResult> onWhatsapp,
        Func<TResult> onRbm,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sms => onSms(),
            _ when this == Call => onCall(),
            _ when this == Email => onEmail(),
            _ when this == Whatsapp => onWhatsapp(),
            _ when this == Rbm => onRbm(),
            _ => otherwise(Value)
        };

    public void Match(Action onSms,
        Action onCall,
        Action onEmail,
        Action onWhatsapp,
        Action onRbm,
        Action<string> otherwise)
    {
        if (this == Sms) onSms();
        else if (this == Call) onCall();
        else if (this == Email) onEmail();
        else if (this == Whatsapp) onWhatsapp();
        else if (this == Rbm) onRbm();
        else otherwise(Value);
    }
}
