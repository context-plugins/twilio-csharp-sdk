using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// A string specifying the communication channel used for the verification attempt.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VerificationAttemptEnumChannels>))]
public sealed record VerificationAttemptEnumChannels : OpenStringEnum<VerificationAttemptEnumChannels>
{
    private VerificationAttemptEnumChannels(string value) : base(value)
    {
    }

    public static readonly VerificationAttemptEnumChannels Sms = new("sms");

    public static readonly VerificationAttemptEnumChannels Call = new("call");

    public static readonly VerificationAttemptEnumChannels Email = new("email");

    public static readonly VerificationAttemptEnumChannels Whatsapp = new("whatsapp");

    public static readonly VerificationAttemptEnumChannels Rbm = new("rbm");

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
